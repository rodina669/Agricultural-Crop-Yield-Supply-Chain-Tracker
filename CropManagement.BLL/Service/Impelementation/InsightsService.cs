using System.Net;
using System.Text;
using CropManagement.BLL.Interfaces;
using CropManagement.BLL.ModelVM.Insights;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Entities;
using CropManagement.DAL.Repo.Abstraction;
using Microsoft.AspNetCore.Identity;

namespace CropManagement.BLL.Service.Impelementation
{
    public class InsightsService : IInsightsService
    {
        // A crop is "due soon" when its expected harvest date is within this many days.
        private const int DueSoonDays = 3;
        // Do not nag about crops that are overdue for longer than this.
        private const int MaxOverdueDays = 30;
        // An anomaly = quantity that differs from the typical (median) harvest by more than 50%.
        private const decimal OutlierRatio = 0.5m;
        private const int MinRecordsForOutlier = 3;

        private readonly IInsightsRepo _repo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly INotificationService _notifier;
        private readonly IEmailService _email;

        public InsightsService(
            IInsightsRepo repo,
            UserManager<ApplicationUser> userManager,
            INotificationService notifier,
            IEmailService email)
        {
            _repo = repo;
            _userManager = userManager;
            _notifier = notifier;
            _email = email;
        }

        public async Task<InsightsVM> GetInsightsAsync()
        {
            var openCrops = await _repo.GetOpenCropsAsync();
            var harvests = await _repo.GetHarvestsWithDistributionsAsync();

            return new InsightsVM
            {
                Alerts = BuildAlerts(openCrops),
                Forecast = BuildForecast(openCrops, harvests),
                Anomalies = BuildAnomalies(harvests)
            };
        }

        // ---------------------------------------------------------------- 1) harvest alerts
        private static List<HarvestAlertVM> BuildAlerts(List<Crop> openCrops)
        {
            var today = DateTime.Today;
            return openCrops
                .Select(c => new HarvestAlertVM
                {
                    CropId = c.ID,
                    CropName = c.CropType.ToString(),
                    FarmName = c.Farm?.Name ?? "-",
                    ExpectedDate = c.ExpectedHarvestDate,
                    DaysLeft = (int)(c.ExpectedHarvestDate.Date - today).TotalDays
                })
                .Where(a => a.DaysLeft <= DueSoonDays && a.DaysLeft >= -MaxOverdueDays)
                .OrderBy(a => a.DaysLeft)
                .ToList();
        }

        private static string DescribeAlert(HarvestAlertVM a)
        {
            var when = a.DaysLeft < 0 ? $"{-a.DaysLeft} day(s) overdue"
                     : a.DaysLeft == 0 ? "today"
                     : $"in {a.DaysLeft} day(s)";
            return $"{a.CropName} on {a.FarmName}: expected harvest {a.ExpectedDate:yyyy-MM-dd} ({when}).";
        }

        public async Task<int> SendHarvestRemindersAsync()
        {
            var openCrops = await _repo.GetOpenCropsAsync();
            var alerts = BuildAlerts(openCrops);
            if (alerts.Count == 0) return 0;

            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            if (admins.Count == 0) return 0;

            var since = DateTime.UtcNow.AddHours(-20);   // same reminder is not repeated within the same day
            var newNotes = new List<Notification>();
            var newAlerts = new HashSet<int>();

            foreach (var alert in alerts)
            {
                var title = alert.IsOverdue ? "Harvest overdue" : "Harvest due soon";
                var message = DescribeAlert(alert);

                foreach (var admin in admins)
                {
                    if (await _repo.NotificationExistsAsync(admin.Id, title, message, since))
                        continue;

                    newNotes.Add(new Notification
                    {
                        RecipientUserId = admin.Id,
                        Title = title,
                        Message = message,
                        CreatedOn = DateTime.UtcNow
                    });
                    newAlerts.Add(alert.CropId);
                }
            }

            if (newNotes.Count == 0) return 0;

            await _repo.AddNotificationsAsync(newNotes);

            var adminIds = admins.Select(a => a.Id).ToList();
            var fresh = alerts.Where(a => newAlerts.Contains(a.CropId)).ToList();

            // One live toast + dashboard refresh (not one toast per crop)
            await _notifier.PushToUsersAsync(adminIds, "Harvest reminders",
                fresh.Count == 1 ? DescribeAlert(fresh[0]) : $"{fresh.Count} crops need harvest attention.");
            await _notifier.PushDashboardChangedAsync();

            // One summary email per admin
            var sb = new StringBuilder("<p>These crops need your attention:</p><ul>");
            foreach (var a in fresh)
                sb.Append("<li>").Append(WebUtility.HtmlEncode(DescribeAlert(a))).Append("</li>");
            sb.Append("</ul>");
            foreach (var admin in admins.Where(a => !string.IsNullOrWhiteSpace(a.Email)))
                await _email.SendAsync(admin.Email!, "AgriChain - Harvest reminders", sb.ToString());

            return fresh.Count;
        }

        // ---------------------------------------------------------------- 2) expected production
        // Simple, explainable estimate: average quantity of past harvests of a crop type
        // multiplied by the number of crops of that type that are not harvested yet.
        private static List<ForecastRowVM> BuildForecast(List<Crop> openCrops, List<HarvestRecord> harvests)
        {
            var rows = new List<ForecastRowVM>();

            foreach (var byType in harvests.GroupBy(h => h.Crop.CropType))
            {
                var open = openCrops.Count(c => c.CropType == byType.Key);
                if (open == 0) continue;

                // Never mix units (kg vs ton): use the unit that has the most records.
                var unitGroup = byType
                    .GroupBy(h => (h.Unit ?? "").Trim().ToLowerInvariant())
                    .OrderByDescending(g => g.Count())
                    .First();

                var avg = unitGroup.Average(h => h.Quantity);
                rows.Add(new ForecastRowVM
                {
                    CropName = byType.Key.ToString(),
                    OpenCrops = open,
                    PastHarvests = unitGroup.Count(),
                    AvgPerHarvest = Math.Round(avg, 2),
                    ExpectedTotal = Math.Round(avg * open, 2),
                    Unit = unitGroup.First().Unit ?? ""
                });
            }

            return rows.OrderByDescending(r => r.ExpectedTotal).ToList();
        }

        // ---------------------------------------------------------------- 3) anomalies
        private static List<AnomalyVM> BuildAnomalies(List<HarvestRecord> harvests)
        {
            var list = new List<AnomalyVM>();

            // a) more quantity distributed than was harvested
            foreach (var h in harvests)
            {
                var distributed = (h.Distributions ?? new List<Distribution>()).Sum(d => d.Quantity);
                if (distributed > h.Quantity)
                {
                    list.Add(new AnomalyVM
                    {
                        HarvestId = h.ID,
                        Severity = "high",
                        Title = $"Over-distributed: {h.Crop.CropType} (harvest #{h.ID})",
                        Detail = $"Distributed {distributed:N1} {h.Unit} but only {h.Quantity:N1} {h.Unit} were harvested."
                    });
                }
            }

            // b) harvest quantity far from the typical value of the same crop (needs enough history)
            foreach (var g in harvests.GroupBy(h => new { h.Crop.CropType, Unit = (h.Unit ?? "").Trim().ToLowerInvariant() }))
            {
                var items = g.ToList();
                if (items.Count < MinRecordsForOutlier) continue;

                var sorted = items.Select(i => i.Quantity).OrderBy(q => q).ToList();
                var mid = sorted.Count / 2;
                var median = sorted.Count % 2 == 1 ? sorted[mid] : (sorted[mid - 1] + sorted[mid]) / 2m;
                if (median <= 0) continue;

                foreach (var h in items)
                {
                    var deviation = Math.Abs(h.Quantity - median) / median;
                    if (deviation > OutlierRatio)
                    {
                        list.Add(new AnomalyVM
                        {
                            HarvestId = h.ID,
                            Severity = "medium",
                            Title = $"Unusual quantity: {g.Key.CropType} (harvest #{h.ID})",
                            Detail = $"{h.Quantity:N1} {h.Unit} vs typical {median:N1} {h.Unit} ({deviation:P0} off)."
                        });
                    }
                }
            }

            return list
                .OrderBy(a => a.Severity == "high" ? 0 : 1)
                .ThenBy(a => a.HarvestId)
                .ToList();
        }
    }
}

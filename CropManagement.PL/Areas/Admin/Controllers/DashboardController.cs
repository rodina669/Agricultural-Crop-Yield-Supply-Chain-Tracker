using System.Net;
using CropManagement.BLL.ModelVM.Home;
using CropManagement.BLL.Settings;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Database;
using CropManagement.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CropManagement.PL.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IDashboardService service;
        private readonly IHomeService homeService;
        private readonly IMakerCheckerService makerChecker;
        private readonly CropManagementDbContext db;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IEmailService emailService;
        private readonly EmailSettings emailSettings;
        private readonly IInsightsService insights;

        public DashboardController(
            IDashboardService service,
            IHomeService homeService,
            IMakerCheckerService makerChecker,
            CropManagementDbContext db,
            UserManager<ApplicationUser> userManager,
            IEmailService emailService,
            IOptions<EmailSettings> emailOptions,
            IInsightsService insights)
        {
            this.service = service;
            this.homeService = homeService;
            this.makerChecker = makerChecker;
            this.db = db;
            this.userManager = userManager;
            this.emailService = emailService;
            this.emailSettings = emailOptions.Value;
            this.insights = insights;
        }

        public async Task<IActionResult> Index()
        {
            var charts = service.GetDashboard();
            var model = homeService.GetHome();

            model.HarvestByCrop = charts.HarvestByCrop;
            model.HarvestByMonth = charts.HarvestByMonth;
            model.DistributionByMonth = charts.DistributionByMonth;
            model.DistributionByDistributor = charts.DistributionByDistributor;
            model.CropsByStage = charts.CropsByStage;

            // Harvest quantities are stored in kilograms; present the dashboard in tons.
            var units = await db.HarvestRecords
                .Where(h => h.IsDelete != true)
                .Select(h => h.Unit)
                .Distinct()
                .ToListAsync();
            var toTons = units.Count == 1 && string.Equals(units[0], "kg", StringComparison.OrdinalIgnoreCase);

            CropManagement.BLL.ModelVM.Dashboard.ChartDataVM Scale(CropManagement.BLL.ModelVM.Dashboard.ChartDataVM chart) =>
                toTons
                    ? new CropManagement.BLL.ModelVM.Dashboard.ChartDataVM
                    {
                        Labels = chart.Labels,
                        Values = chart.Values.Select(v => Math.Round(v / 1000m, 2)).ToList()
                    }
                    : chart;

            model.HarvestByMonth = Scale(charts.HarvestByMonth);
            model.DistributionByMonth = Scale(charts.DistributionByMonth);

            var cropTypeCounts = await db.Crops
                .Where(c => c.IsDelete != true)
                .GroupBy(c => c.CropType)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .OrderBy(x => x.Type)
                .ToListAsync();

            model.CropsByType = new CropManagement.BLL.ModelVM.Dashboard.ChartDataVM
            {
                Labels = cropTypeCounts.Select(x => x.Type.ToString()).ToList(),
                Values = cropTypeCounts.Select(x => (decimal)x.Count).ToList()
            };

            model.PendingApprovals = await makerChecker.GetPendingFarmRequestCountAsync();
            model.TotalUsers = await userManager.Users.CountAsync();
            model.BlockedUsers = await userManager.Users
                .CountAsync(u => u.LockoutEnd != null && u.LockoutEnd > DateTimeOffset.UtcNow);
            model.PartnerTypes = await db.Distributors
                .Where(d => d.IsDelete != true)
                .Select(d => d.Type)
                .Distinct()
                .CountAsync();

            var monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            model.HarvestThisMonth = await db.HarvestRecords
                .Where(h => h.IsDelete != true && h.HarvestDate >= monthStart)
                .SumAsync(h => (decimal?)h.Quantity) ?? 0;

            model.Insights = await insights.GetInsightsAsync();

            var uid = userManager.GetUserId(User);
            if (!string.IsNullOrEmpty(uid))
            {
                model.RecentActivities = await db.Notifications
                    .Where(n => n.RecipientUserId == uid)
                    .OrderByDescending(n => n.CreatedOn)
                    .Take(4)
                    .Select(n => new ActivityVM
                    {
                        Title = n.Title,
                        Message = n.Message,
                        Icon = "bell",
                        CreatedOn = n.CreatedOn
                    })
                    .AsNoTracking()
                    .ToListAsync();
            }

            return View(model);
        }

        // "Check harvest alerts now" button on the dashboard (the background worker does the same every 6 hours)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckAlerts()
        {
            var created = await insights.SendHarvestRemindersAsync();
            TempData["Success"] = created > 0
                ? $"{created} new harvest reminder(s) sent to the administrators."
                : "No new harvest reminders (nothing is due, or today's reminders were already sent).";
            return RedirectToAction(nameof(Index));
        }

        // "Email me this report" button on the dashboard
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendReport()
        {
            var admin = await userManager.GetUserAsync(User);
            if (admin == null || string.IsNullOrWhiteSpace(admin.Email))
            {
                TempData["ErrorMessage"] = "Your account has no email address.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(emailSettings.Username) || string.IsNullOrWhiteSpace(emailSettings.Password))
            {
                TempData["ErrorMessage"] = "Email is not configured. Set Email:Username and Email:Password (user-secrets) first.";
                return RedirectToAction(nameof(Index));
            }

            var home = homeService.GetHome();
            var pending = await makerChecker.GetPendingFarmRequestCountAsync();
            var totalUsers = await userManager.Users.CountAsync();
            var blockedUsers = await userManager.Users
                .CountAsync(u => u.LockoutEnd != null && u.LockoutEnd > DateTimeOffset.UtcNow);

            var body =
                $"<p>Generated {DateTime.Now:yyyy-MM-dd HH:mm}</p>" +
                CropManagement.BLL.Service.Impelementation.EmailTemplate.Table(new (string, string)[]
                {
                    ("Farms", home.FarmCount.ToString()),
                    ("Total area (feddan)", home.TotalArea.ToString("N1")),
                    ("Crops", home.CropCount.ToString()),
                    ("Care operations", home.CareOperationCount.ToString()),
                    ("Harvest records", home.HarvestCount.ToString()),
                    ("Total harvest", home.HarvestTotal.ToString("N0")),
                    ("Distributors", home.DistributorCount.ToString()),
                    ("Distributions", home.DistributionCount.ToString()),
                    ("Pending farm approvals", pending.ToString()),
                    ("Users", totalUsers.ToString()),
                    ("Blocked users", blockedUsers.ToString())
                });

            await emailService.SendAsync(admin.Email, "AgriChain - Summary report", body);
            TempData["Success"] = $"Report sent to {admin.Email}.";
            return RedirectToAction(nameof(Index));
        }
    }
}

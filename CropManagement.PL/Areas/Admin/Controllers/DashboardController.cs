using CropManagement.BLL.ModelVM.Home;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Database;
using CropManagement.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

        public DashboardController(
            IDashboardService service,
            IHomeService homeService,
            IMakerCheckerService makerChecker,
            CropManagementDbContext db,
            UserManager<ApplicationUser> userManager)
        {
            this.service = service;
            this.homeService = homeService;
            this.makerChecker = makerChecker;
            this.db = db;
            this.userManager = userManager;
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
            model.PartnerTypes = await db.Distributors
                .Where(d => d.IsDelete != true)
                .Select(d => d.Type)
                .Distinct()
                .CountAsync();

            var monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            model.HarvestThisMonth = await db.HarvestRecords
                .Where(h => h.IsDelete != true && h.HarvestDate >= monthStart)
                .SumAsync(h => (decimal?)h.Quantity) ?? 0;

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
    }
}

using CropManagement.DAL.Database;
using CropManagement.DAL.Enums;
using CropManagement.PL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CropManagement.PL.Controllers
{
    public class ReportsController : Controller
    {
        private readonly CropManagementDbContext _context = new CropManagementDbContext();

        public IActionResult Index(int? farmId, int? year)
        {
            int selectedYear;

            if (year != null)
            {
                selectedYear = year.Value;         
            }
            else if (_context.HarvestRecords.Any())
            {
                selectedYear = _context.HarvestRecords.Max(h => h.HarvestDate.Year);
            }
            else
            {
                selectedYear = DateTime.Now.Year;  
            }

            decimal area;

            if (farmId != null)
            {
                area = _context.Farms
                    .Where(f => f.ID == farmId)
                    .Select(f => f.Area)
                    .FirstOrDefault();
            }
            else
            {
                area = _context.Farms.Sum(f => f.Area);
            }

            var totals = _context.HarvestRecords
                .Where(h => h.HarvestDate.Year == selectedYear
                         && (farmId == null || h.Crop.FarmId == farmId))
                .GroupBy(h => new { h.Crop.CropType, h.Unit })
                .Select(g => new { g.Key.CropType, g.Key.Unit, Total = g.Sum(h => h.Quantity) })
                .ToList()
                .Select(x => new CropTotalRow(
                    x.CropType,
                    x.Unit,
                    x.Total,
                    area > 0 ? Math.Round(x.Total / area, 2) : null))   
                .OrderByDescending(x => x.TotalQuantity)
                .ToList();

            var distribution = _context.Distributions
                .Where(d => d.HarvestRecord.HarvestDate.Year == selectedYear
                         && (farmId == null || d.HarvestRecord.Crop.FarmId == farmId))
                .GroupBy(d => new { d.Distributor.Name, d.Distributor.Type, d.HarvestRecord.Unit })
                .Select(g => new { g.Key.Name, g.Key.Type, g.Key.Unit, Qty = g.Sum(d => d.Quantity) })
                .ToList()
                .Select(x => new DistributionRow(x.Name, x.Type, x.Unit, x.Qty))
                .OrderByDescending(x => x.Quantity)
                .ToList();

            var inProgress = _context.Crops
                .Where(c => c.GrowthStage != GrowthStage.Harvested
                         && (farmId == null || c.FarmId == farmId))
                .OrderBy(c => c.ExpectedHarvestDate)
                .Select(c => new { FarmName = c.Farm.Name, c.CropType, c.GrowthStage, c.PlantingDate, c.ExpectedHarvestDate })
                .ToList()
                .Select(c => new CropInProgressRow(c.FarmName, c.CropType, c.GrowthStage, c.PlantingDate, c.ExpectedHarvestDate))
                .ToList();

            var model = new FarmReportViewModel
            {
                FarmId = farmId,
                Year = selectedYear,
                Area = area,
                Farms = _context.Farms
                    .OrderBy(f => f.Name)
                    .Select(f => new SelectListItem { Value = f.ID.ToString(), Text = f.Name })
                    .ToList(),
                CropTotals = totals,
                DistributionBreakdown = distribution,
                CropsInProgress = inProgress
            };

            return View(model);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _context.Dispose();
            base.Dispose(disposing);
        }
    }
}

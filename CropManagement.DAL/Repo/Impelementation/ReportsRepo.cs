using CropManagement.DAL.Database;
using CropManagement.DAL.Entities;
using CropManagement.DAL.Enums;
using CropManagement.DAL.Repo.Abstraction;

namespace CropManagement.DAL.Repo.Impelementation
{
    public class ReportsRepo : IReportsRepo
    {
        private readonly CropManagementDbContext _context;
        public ReportsRepo(CropManagementDbContext context) { _context = context; }

        public int GetDefaultYear()
            => _context.HarvestRecords.Any()
                ? _context.HarvestRecords.Max(h => h.HarvestDate.Year)
                : DateTime.Now.Year;

        public decimal GetArea(int? farmId)
            => farmId != null
                ? _context.Farms.Where(f => f.ID == farmId).Select(f => f.Area).FirstOrDefault()
                : _context.Farms.Sum(f => f.Area);

        public List<(CropType CropType, string Unit, decimal Total)> GetCropTotals(int year, int? farmId)
            => _context.HarvestRecords
                .Where(h => h.HarvestDate.Year == year && (farmId == null || h.Crop.FarmId == farmId))
                .GroupBy(h => new { h.Crop.CropType, h.Unit })
                .Select(g => new { g.Key.CropType, g.Key.Unit, Total = g.Sum(h => h.Quantity) })
                .ToList()
                .Select(x => (x.CropType, x.Unit, x.Total))
                .ToList();

        public List<(string Name, DistributorType Type, string Unit, decimal Qty)> GetDistribution(int year, int? farmId)
            => _context.Distributions
                .Where(d => d.HarvestRecord.HarvestDate.Year == year && (farmId == null || d.HarvestRecord.Crop.FarmId == farmId))
                .GroupBy(d => new { d.Distributor.Name, d.Distributor.Type, d.HarvestRecord.Unit })
                .Select(g => new { g.Key.Name, g.Key.Type, g.Key.Unit, Qty = g.Sum(d => d.Quantity) })
                .ToList()
                .Select(x => (x.Name, x.Type, x.Unit, x.Qty))
                .ToList();

        public List<(string FarmName, CropType CropType, GrowthStage Stage, DateTime PlantingDate, DateTime ExpectedHarvestDate)> GetCropsInProgress(int? farmId)
            => _context.Crops
                .Where(c => c.GrowthStage != GrowthStage.Harvested && (farmId == null || c.FarmId == farmId))
                .OrderBy(c => c.ExpectedHarvestDate)
                .Select(c => new { FarmName = c.Farm.Name, c.CropType, c.GrowthStage, c.PlantingDate, c.ExpectedHarvestDate })
                .ToList()
                .Select(c => (c.FarmName, c.CropType, c.GrowthStage, c.PlantingDate, c.ExpectedHarvestDate))
                .ToList();

        public List<(int Id, string Name)> GetFarmOptions()
            => _context.Farms.OrderBy(f => f.Name).Select(f => new { f.ID, f.Name }).ToList()
                .Select(f => (f.ID, f.Name)).ToList();
    }
}

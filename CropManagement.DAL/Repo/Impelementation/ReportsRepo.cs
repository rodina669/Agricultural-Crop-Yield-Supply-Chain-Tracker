using CropManagement.DAL.Database;
using CropManagement.DAL.Enums;
using CropManagement.DAL.Repo.Abstraction;

namespace CropManagement.DAL.Repo.Impelementation
{
    public class ReportsRepo : IReportsRepo
    {
        private readonly CropManagementDbContext _context;
        public ReportsRepo(CropManagementDbContext context) { _context = context; }

        public DateTime? GetLatestActivity()
        {
            var lastHarvest = _context.HarvestRecords
                .Where(h => h.IsDelete != true)
                .Max(h => (DateTime?)h.HarvestDate);
            var lastDistribution = _context.Distributions
                .Where(d => d.IsDelete != true)
                .Max(d => (DateTime?)d.Date);

            var values = new[] { lastHarvest, lastDistribution }
                .Where(x => x.HasValue)
                .Select(x => x!.Value)
                .ToList();

            return values.Count == 0 ? null : values.Max();
        }

        public decimal GetArea(int? farmId)
            => farmId != null
                ? _context.Farms.Where(f => f.ID == farmId).Select(f => f.Area).FirstOrDefault()
                : _context.Farms.Where(f => f.IsDelete != true).Sum(f => f.Area);

        public List<(int Id, string Name)> GetFarmOptions()
            => _context.Farms
                .Where(f => f.IsDelete != true)
                .OrderBy(f => f.Name)
                .Select(f => new { f.ID, f.Name })
                .ToList()
                .Select(f => (f.ID, f.Name))
                .ToList();

        public List<(DateTime Date, decimal Quantity, string Unit, CropType CropType)> GetHarvestRows(
            DateTime from, DateTime to, int? farmId, CropType? cropType)
            => _context.HarvestRecords
                .Where(h => h.IsDelete != true && h.HarvestDate >= from && h.HarvestDate < to
                    && (farmId == null || h.Crop.FarmId == farmId)
                    && (cropType == null || h.Crop.CropType == cropType))
                .Select(h => new { h.HarvestDate, h.Quantity, h.Unit, h.Crop.CropType })
                .ToList()
                .Select(h => (h.HarvestDate, h.Quantity, h.Unit, h.CropType))
                .ToList();

        public List<(DateTime Date, decimal Quantity, DistributorType Type)> GetDistributionRows(
            DateTime from, DateTime to, int? farmId, CropType? cropType)
            => _context.Distributions
                .Where(d => d.IsDelete != true && d.Date >= from && d.Date < to
                    && (farmId == null || d.HarvestRecord.Crop.FarmId == farmId)
                    && (cropType == null || d.HarvestRecord.Crop.CropType == cropType))
                .Select(d => new { d.Date, d.Quantity, d.Distributor.Type })
                .ToList()
                .Select(d => (d.Date, d.Quantity, d.Type))
                .ToList();

        public List<(string Farm, decimal Area, int Crops, decimal Quantity)> GetFarmPerformance(
            DateTime from, DateTime to, CropType? cropType)
            => _context.Farms
                .Where(f => f.IsDelete != true)
                .Select(f => new
                {
                    f.Name,
                    f.Area,
                    Crops = f.Crops!.Count(c => c.IsDelete != true && (cropType == null || c.CropType == cropType)),
                    Quantity = f.Crops!
                        .Where(c => c.IsDelete != true && (cropType == null || c.CropType == cropType))
                        .SelectMany(c => c.HarvestRecords!)
                        .Where(h => h.IsDelete != true && h.HarvestDate >= from && h.HarvestDate < to)
                        .Sum(h => (decimal?)h.Quantity) ?? 0m
                })
                .ToList()
                .Select(f => (f.Name, f.Area, f.Crops, f.Quantity))
                .ToList();
    }
}

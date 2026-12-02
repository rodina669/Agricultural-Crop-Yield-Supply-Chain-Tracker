using CropManagement.DAL.Database;
using CropManagement.DAL.Enums;
using CropManagement.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.DAL.Repo.Impelementation
{
    public class DashboardRepo : IDashboardRepo
    {
        private readonly CropManagementDbContext db;
        public DashboardRepo(CropManagementDbContext context) { db = context; }

        public int FarmCount() => db.Farms.Count(f => f.IsDelete != true);

        public int ActiveCropCount() =>
            db.Crops.Count(c => c.IsDelete != true && c.GrowthStage != GrowthStage.Harvested);

        public decimal HarvestThisYear()
        {
            var from = DateTime.Now.AddMonths(-12);
            return db.HarvestRecords
                    .Where(h => h.IsDelete != true && h.HarvestDate >= from)
                    .Sum(h => (decimal?)h.Quantity) ?? 0;
        }

        public decimal TotalDistributed() =>
            db.Distributions.Where(d => d.IsDelete != true).Sum(d => (decimal?)d.Quantity) ?? 0;

        public List<(string Label, decimal Value)> HarvestByCrop() =>
            db.HarvestRecords.Include(h => h.Crop)
              .Where(h => h.IsDelete != true)
              .AsEnumerable()
              .GroupBy(h => h.Crop.CropType.ToString())
              .Select(g => (g.Key, g.Sum(x => x.Quantity)))
              .ToList();

        public List<(string Label, decimal Value)> HarvestByMonth()
        {
            var from = DateTime.Now.AddMonths(-12);
            return db.HarvestRecords
                    .Where(h => h.IsDelete != true && h.HarvestDate >= from)
                    .AsEnumerable()
                    .GroupBy(h => new { h.HarvestDate.Year, h.HarvestDate.Month })
                    .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                    .Select(g => (new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"), g.Sum(x => x.Quantity)))
                    .ToList();
        }

        public List<(string Label, decimal Value)> DistributionByDistributor() =>
            db.Distributions.Include(d => d.Distributor)
              .Where(d => d.IsDelete != true)
              .AsEnumerable()
              .GroupBy(d => d.Distributor.Name)
              .Select(g => (g.Key, g.Sum(x => x.Quantity)))
              .ToList();

        public List<(string Label, decimal Value)> CropsByStage() =>
            db.Crops
              .Where(c => c.IsDelete != true)
              .AsEnumerable()
              .GroupBy(c => c.GrowthStage.ToString())
              .Select(g => (g.Key, (decimal)g.Count()))
              .ToList();
    }
}

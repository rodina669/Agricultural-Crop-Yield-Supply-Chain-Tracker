using CropManagement.DAL.Database;
using CropManagement.DAL.Entities;
using CropManagement.DAL.Enums;
using CropManagement.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.DAL.Repo.Impelementation
{
    public class HomeRepo : IHomeRepo
    {
        private readonly CropManagementDbContext db;
        public HomeRepo(CropManagementDbContext context) { db = context; }

        public int FarmCount() => db.Farms.Count(f => f.IsDelete != true);
        public int CropCount() => db.Crops.Count(c => c.IsDelete != true);
        public int CareOperationCount() => db.CareOperations.Count(o => o.IsDelete != true);
        public int HarvestCount() => db.HarvestRecords.Count(h => h.IsDelete != true);

        public int DistributorCount() => db.Distributors.Count(d => d.IsDelete != true);

        public int DistributionCount() => db.Distributions.Count(d => d.IsDelete != true);

        public decimal HarvestTotal() =>
            db.HarvestRecords.Where(h => h.IsDelete != true).Sum(h => (decimal?)h.Quantity) ?? 0;

        public decimal TotalArea() =>
            db.Farms.Where(f => f.IsDelete != true).Sum(f => (decimal?)f.Area) ?? 0;

        public List<Farm> RecentFarms(int take) =>
            db.Farms.Where(f => f.IsDelete != true).OrderByDescending(f => f.ID).Take(take).ToList();

        public List<HarvestRecord> RecentHarvests(int take) =>
            db.HarvestRecords.Include(h => h.Crop).ThenInclude(c => c.Farm)
              .Where(h => h.IsDelete != true)
              .OrderByDescending(h => h.HarvestDate).Take(take).ToList();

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

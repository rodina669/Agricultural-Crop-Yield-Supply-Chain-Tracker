using CropManagement.DAL.Database;
using CropManagement.DAL.Entities;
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

        public decimal HarvestTotal() =>
            db.HarvestRecords.Where(h => h.IsDelete != true).Sum(h => (decimal?)h.Quantity) ?? 0;

        public decimal TotalArea() =>
            db.Farms.Where(f => f.IsDelete != true).Sum(f => (decimal?)f.Area) ?? 0;

        public List<Farm> RecentFarms(int take) =>
            db.Farms.Where(f => f.IsDelete != true).OrderByDescending(f => f.ID).Take(take).ToList();

        public List<HarvestRecord> RecentHarvests(int take) =>
            db.HarvestRecords.Include(h => h.Crop)
              .Where(h => h.IsDelete != true)
              .OrderByDescending(h => h.HarvestDate).Take(take).ToList();
    }
}

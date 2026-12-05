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

        private DateTime LatestActivityMonth()
        {
            var lastHarvest = db.HarvestRecords
                .Where(h => h.IsDelete != true)
                .Max(h => (DateTime?)h.HarvestDate);
            var lastDistribution = db.Distributions
                .Where(d => d.IsDelete != true)
                .Max(d => (DateTime?)d.Date);

            var latest = new[] { lastHarvest, lastDistribution }
                .Where(x => x.HasValue)
                .Select(x => x!.Value)
                .DefaultIfEmpty(DateTime.Now)
                .Max();

            return new DateTime(latest.Year, latest.Month, 1);
        }

        private List<(string Label, decimal Value)> MonthSeries(IEnumerable<(DateTime Date, decimal Value)> rows)
        {
            var end = LatestActivityMonth();
            var start = end.AddMonths(-7);
            var grouped = rows
                .Where(r => r.Date >= start && r.Date < end.AddMonths(1))
                .GroupBy(r => new { r.Date.Year, r.Date.Month })
                .ToDictionary(g => new DateTime(g.Key.Year, g.Key.Month, 1), g => g.Sum(x => x.Value));

            var series = new List<(string Label, decimal Value)>();
            for (int i = 0; i < 8; i++)
            {
                var month = start.AddMonths(i);
                series.Add((month.ToString("MMM yyyy"), grouped.TryGetValue(month, out var v) ? v : 0m));
            }
            return series;
        }

        public List<(string Label, decimal Value)> HarvestByMonth()
        {
            var rows = db.HarvestRecords
                .Where(h => h.IsDelete != true)
                .Select(h => new { h.HarvestDate, h.Quantity })
                .AsEnumerable()
                .Select(h => (h.HarvestDate, h.Quantity));
            return MonthSeries(rows);
        }

        public List<(string Label, decimal Value)> DistributionByMonth()
        {
            var rows = db.Distributions
                .Where(d => d.IsDelete != true)
                .Select(d => new { d.Date, d.Quantity })
                .AsEnumerable()
                .Select(d => (d.Date, d.Quantity));
            return MonthSeries(rows);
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

using CropManagement.BLL.ModelVM.Reports;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Enums;
using CropManagement.DAL.Repo.Abstraction;

namespace CropManagement.BLL.Service.Impelementation
{
    public class ReportsService : IReportsService
    {
        private readonly IReportsRepo _repo;
        public ReportsService(IReportsRepo repo) { _repo = repo; }

        public ReportsVM GetReport(DateTime? from, DateTime? to, int? farmId, CropType? cropType, string? range)
        {
            var today = DateTime.Today;
            var selectedRange = string.IsNullOrWhiteSpace(range) ? "365" : range;

            DateTime start;
            DateTime end;
            if (from.HasValue || to.HasValue)
            {
                start = (from ?? today.AddMonths(-11)).Date;
                end = (to ?? today).Date.AddDays(1);
                selectedRange = "custom";
            }
            else
            {
                var days = selectedRange switch
                {
                    "90" => 90,
                    "180" => 180,
                    _ => 365
                };
                // Anchor relative ranges on the latest recorded activity so the
                // report always covers real data, even for historical datasets.
                var anchor = _repo.GetLatestActivity() ?? today;
                end = anchor.Date.AddDays(1);
                start = end.AddDays(-days);
                if (selectedRange != "90" && selectedRange != "180") selectedRange = "365";
            }

            if (end <= start) end = start.AddDays(1);

            var harvests = _repo.GetHarvestRows(start, end, farmId, cropType);
            var distributions = _repo.GetDistributionRows(start, end, farmId, cropType);
            var farmPerformance = _repo.GetFarmPerformance(start, end, cropType);
            var area = farmId != null ? _repo.GetArea(farmId) : farmPerformance.Sum(f => f.Area);

            // Quantities are stored in kilograms; reports present production in tons.
            bool inTons = harvests.Count == 0 || harvests.All(h => string.Equals(h.Unit, "kg", StringComparison.OrdinalIgnoreCase));
            decimal Convert(decimal q) => inTons ? Math.Round(q / 1000m, 2) : q;

            var totalProduction = Convert(harvests.Sum(h => h.Quantity));
            var distributed = Convert(distributions.Sum(d => d.Quantity));

            var model = new ReportsVM
            {
                From = start,
                To = end.AddDays(-1),
                FarmId = farmId,
                Crop = cropType,
                Range = selectedRange,
                Farms = _repo.GetFarmOptions().Select(f => new FarmOptionVM { Id = f.Id, Name = f.Name }).ToList(),
                CropTypes = Enum.GetValues<CropType>().ToList(),
                TotalProduction = totalProduction,
                HarvestRecords = harvests.Count,
                Distributed = distributed,
                DistributionRecords = distributions.Count,
                TotalArea = area,
                AverageYield = area > 0 ? Math.Round(totalProduction / area, 2) : 0
            };

            // Monthly series (production vs distribution) — always exactly 12 months
            var lastMonth = new DateTime(end.Year, end.Month, 1);
            var months = Enumerable.Range(0, 12)
                .Select(i => lastMonth.AddMonths(i - 11))
                .ToList();

            model.MonthLabels = months.Select(m => m.ToString("MMM")).ToList();
            model.MonthProduction = months
                .Select(m => Convert(harvests.Where(h => h.Date.Year == m.Year && h.Date.Month == m.Month).Sum(h => h.Quantity)))
                .ToList();
            model.MonthDistribution = months
                .Select(m => Convert(distributions.Where(d => d.Date.Year == m.Year && d.Date.Month == m.Month).Sum(d => d.Quantity)))
                .ToList();

            // Share by crop type (all types are listed so zero rows stay visible)
            var byCrop = harvests
                .GroupBy(h => h.CropType)
                .ToDictionary(g => g.Key, g => new { Qty = Convert(g.Sum(h => h.Quantity)), Lots = g.Count() });

            var cropTotal = byCrop.Values.Sum(x => x.Qty);
            model.CropShares = Enum.GetValues<CropType>()
                .Select(type =>
                {
                    byCrop.TryGetValue(type, out var row);
                    var qty = row?.Qty ?? 0m;
                    return new CropShareRow
                    {
                        CropType = type.ToString(),
                        Quantity = qty,
                        Lots = row?.Lots ?? 0,
                        Share = cropTotal > 0 ? Math.Round(qty / cropTotal * 100m, 0) : 0
                    };
                })
                .OrderByDescending(x => x.Quantity)
                .ToList();

            // Farm performance
            var farmTotal = farmPerformance.Sum(f => Convert(f.Quantity));
            model.FarmPerformance = farmPerformance
                .Select(f => new FarmPerformanceRow
                {
                    Name = f.Farm,
                    Area = f.Area,
                    Crops = f.Crops,
                    Quantity = Convert(f.Quantity),
                    PerFeddan = f.Area > 0 ? Math.Round(Convert(f.Quantity) / f.Area, 2) : 0,
                    SharePercent = farmTotal > 0 ? Math.Round(Convert(f.Quantity) / farmTotal * 100m, 0) : 0
                })
                .OrderByDescending(f => f.Quantity)
                .ToList();

            // Distribution by distributor type
            model.DistributionTypes = distributions
                .GroupBy(d => d.Type)
                .Select(g => new DistributionTypeRow
                {
                    Label = g.Key.ToString(),
                    Records = g.Count(),
                    Quantity = Convert(g.Sum(d => d.Quantity))
                })
                .OrderByDescending(x => x.Records)
                .ToList();

            return model;
        }
    }
}

using CropManagement.BLL.ModelVM.Reports;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Repo.Abstraction;

namespace CropManagement.BLL.Service.Impelementation
{
    public class ReportsService : IReportsService
    {
        private readonly IReportsRepo _repo;
        public ReportsService(IReportsRepo repo) { _repo = repo; }

        public FarmReportVM GetReport(int? farmId, int? year)
        {
            int selectedYear = year ?? _repo.GetDefaultYear();
            decimal area = _repo.GetArea(farmId);

            return new FarmReportVM
            {
                FarmId = farmId,
                Year = selectedYear,
                Area = area,
                Farms = _repo.GetFarmOptions().Select(f => new FarmOptionVM { Id = f.Id, Name = f.Name }).ToList(),
                CropTotals = _repo.GetCropTotals(selectedYear, farmId)
                    .Select(x => new CropTotalRow(x.CropType, x.Unit, x.Total, area > 0 ? Math.Round(x.Total / area, 2) : null))
                    .OrderByDescending(x => x.TotalQuantity).ToList(),
                DistributionBreakdown = _repo.GetDistribution(selectedYear, farmId)
                    .Select(x => new DistributionRow(x.Name, x.Type, x.Unit, x.Qty))
                    .OrderByDescending(x => x.Quantity).ToList(),
                CropsInProgress = _repo.GetCropsInProgress(farmId)
                    .Select(c => new CropInProgressRow(c.FarmName, c.CropType, c.Stage, c.PlantingDate, c.ExpectedHarvestDate)).ToList()
            };
        }
    }
}

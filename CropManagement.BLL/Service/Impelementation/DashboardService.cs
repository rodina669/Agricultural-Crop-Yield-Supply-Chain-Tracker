using CropManagement.BLL.ModelVM.Dashboard;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Repo.Abstraction;
using CropManagement.DAL.Repo.Impelementation;

namespace CropManagement.BLL.Service.Impelementation
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepo repo;
        public DashboardService(IDashboardRepo repo) { this.repo = repo; }

        private static ChartDataVM ToChart(List<(string Label, decimal Value)> data) => new()
        {
            Labels = data.Select(x => x.Label).ToList(),
            Values = data.Select(x => x.Value).ToList()
        };

        public DashboardVM GetDashboard() => new()
        {
            Farms = repo.FarmCount(),
            ActiveCrops = repo.ActiveCropCount(),
            HarvestThisYear = repo.HarvestThisYear(),
            TotalDistributed = repo.TotalDistributed(),
            HarvestByCrop = ToChart(repo.HarvestByCrop()),
            HarvestByMonth = ToChart(repo.HarvestByMonth()),
            DistributionByMonth = ToChart(repo.DistributionByMonth()),
            DistributionByDistributor = ToChart(repo.DistributionByDistributor()),
            CropsByStage = ToChart(repo.CropsByStage())
        };
    }
}

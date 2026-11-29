using CropManagement.BLL.ModelVM.Dashboard;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Repo.Abstraction;
using CropManagement.DAL.Repo.Impelementation;

namespace CropManagement.BLL.Service.Impelementation
{
    public class DashboardService : IDashboardService
    {
        // مؤقتًا new زي باقي الـ Services، وهنحوله Constructor Injection لما DI يتفعّل
        private readonly IDashboardRepo repo = new DashboardRepo();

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
            DistributionByDistributor = ToChart(repo.DistributionByDistributor()),
            CropsByStage = ToChart(repo.CropsByStage())
        };
    }
}

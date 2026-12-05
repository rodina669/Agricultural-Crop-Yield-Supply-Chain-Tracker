using CropManagement.BLL.ModelVM.Dashboard;
using CropManagement.BLL.ModelVM.Home;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Repo.Abstraction;
using CropManagement.DAL.Repo.Impelementation;

namespace CropManagement.BLL.Service.Impelementation
{
    public class HomeService : IHomeService
    {
        private readonly IHomeRepo repo;
        public HomeService(IHomeRepo repo) { this.repo = repo; }

        private static ChartDataVM ToChart(List<(string Label, decimal Value)> data) => new()
        {
            Labels = data.Select(x => x.Label).ToList(),
            Values = data.Select(x => x.Value).ToList()
        };

        private static string CropImage(string cropType, string? imageName)
        {
            if (!string.IsNullOrWhiteSpace(imageName) && RecordImageCatalog.IsAllowed("Crop", imageName))
            {
                return imageName;
            }

            return cropType switch
            {
                "Wheat" => "wheat.jpg",
                "Corn" => "corn.jpg",
                _ => "produce.jpg"
            };
        }

        public HomeVM GetHome() => new()
        {
            FarmCount = repo.FarmCount(),
            CropCount = repo.CropCount(),
            CareOperationCount = repo.CareOperationCount(),
            HarvestCount = repo.HarvestCount(),
            DistributorCount = repo.DistributorCount(),
            DistributionCount = repo.DistributionCount(),
            HarvestTotal = repo.HarvestTotal(),
            TotalArea = repo.TotalArea(),
            HarvestByCrop = ToChart(repo.HarvestByCrop()),
            HarvestByMonth = ToChart(repo.HarvestByMonth()),
            DistributionByDistributor = ToChart(repo.DistributionByDistributor()),
            CropsByStage = ToChart(repo.CropsByStage()),
            RecentFarms = repo.RecentFarms(4).Select(f => new RecentFarmVM
            {
                ID = f.ID,
                Name = f.Name,
                Location = f.Location,
                Area = f.Area,
                ImageName = f.ImageName
            }).ToList(),
            RecentHarvests = repo.RecentHarvests(5).Select(h => new RecentHarvestVM
            {
                ID = h.ID,
                CropType = h.Crop.CropType.ToString(),
                ImageName = CropImage(h.Crop.CropType.ToString(), h.Crop.ImageName),
                FarmName = h.Crop.Farm?.Name ?? "",
                HarvestDate = h.HarvestDate,
                Quantity = h.Quantity,
                Unit = h.Unit
            }).ToList()
        };
    }
}

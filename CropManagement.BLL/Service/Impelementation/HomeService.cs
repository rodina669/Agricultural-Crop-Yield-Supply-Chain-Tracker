using CropManagement.BLL.ModelVM.Home;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Repo.Abstraction;
using CropManagement.DAL.Repo.Impelementation;

namespace CropManagement.BLL.Service.Impelementation
{
    public class HomeService : IHomeService
    {
        // مؤقتًا new زي باقي المشروع، ويتحوّل Constructor Injection مع الـ DI
        private readonly IHomeRepo repo = new HomeRepo();

        public HomeVM GetHome() => new()
        {
            FarmCount = repo.FarmCount(),
            CropCount = repo.CropCount(),
            CareOperationCount = repo.CareOperationCount(),
            HarvestCount = repo.HarvestCount(),
            HarvestTotal = repo.HarvestTotal(),
            TotalArea = repo.TotalArea(),
            RecentFarms = repo.RecentFarms(4).Select(f => new RecentFarmVM
            {
                ID = f.ID, Name = f.Name, Location = f.Location, Area = f.Area
            }).ToList(),
            RecentHarvests = repo.RecentHarvests(5).Select(h => new RecentHarvestVM
            {
                ID = h.ID, CropType = h.Crop.CropType.ToString(), HarvestDate = h.HarvestDate,
                Quantity = h.Quantity, Unit = h.Unit
            }).ToList()
        };
    }
}

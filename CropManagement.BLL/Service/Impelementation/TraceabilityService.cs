using CropManagement.BLL.ModelVM;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Repo.Abstraction;

namespace CropManagement.BLL.Service.Impelementation
{
    public class TraceabilityService : ITraceabilityService
    {
        private readonly ITraceabilityRepo _repo;

        // Dependency Injection (registered in Program.cs)
        public TraceabilityService(ITraceabilityRepo repo)
        {
            _repo = repo;
        }

        public async Task<TraceabilityVM> GetAsync(int? harvestId)
        {
            var vm = new TraceabilityVM { SelectedHarvestId = harvestId };

            var allHarvests = await _repo.GetAllHarvestsAsync();
            vm.Harvests = allHarvests.Select(h => new LookupItemVM
            {
                Id = h.ID,
                Text = $"{h.Crop?.Farm?.Name} | {h.Crop?.CropType} | {h.HarvestDate:yyyy-MM-dd} | {h.Quantity:0.##} {h.Unit}"
            }).ToList();

            if (harvestId == null) return vm;

            var harvest = await _repo.GetHarvestTraceAsync(harvestId.Value);
            if (harvest == null) return vm;

            var distributions = harvest.Distributions ?? new();
            var totalDistributed = distributions.Sum(d => d.Quantity);

            vm.HasResult = true;

            vm.FarmName = harvest.Crop.Farm.Name;
            vm.FarmLocation = harvest.Crop.Farm.Location;
            vm.FarmOwner = harvest.Crop.Farm.Owner;
            vm.FarmArea = harvest.Crop.Farm.Area;
            vm.FarmImageName = harvest.Crop.Farm.ImageName;

            vm.CropName = harvest.Crop.CropType.ToString();
            vm.CropImageName = harvest.Crop.ImageName;
            vm.PlantingDate = harvest.Crop.PlantingDate;
            vm.ExpectedHarvestDate = harvest.Crop.ExpectedHarvestDate;
            vm.GrowthStage = harvest.Crop.GrowthStage.ToString();
            vm.CareOperationCount = harvest.Crop.CareOperations?.Count ?? 0;

            vm.HarvestDate = harvest.HarvestDate;
            vm.HarvestQuantity = harvest.Quantity;
            vm.HarvestImageName = harvest.ImageName;
            vm.Unit = harvest.Unit;
            vm.DistributionImageName = distributions.OrderBy(d => d.Date)
                .Select(d => d.ImageName)
                .FirstOrDefault() ?? "truck.jpg";

            vm.Distributors = distributions
                .OrderBy(d => d.Date)
                .Select(d => new TraceabilityDistributorRowVM
                {
                    DistributorName = d.Distributor?.Name ?? "-",
                    DistributorType = d.Distributor?.Type.ToString() ?? "-",
                    Contact = d.Distributor?.Contact ?? "-",
                    ImageName = d.Distributor?.ImageName ?? "market.jpg",
                    Quantity = d.Quantity,
                    Date = d.Date
                }).ToList();

            vm.TotalDistributed = totalDistributed;
            vm.Remaining = harvest.Quantity - totalDistributed;

            return vm;
        }
    }
}

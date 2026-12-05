using CropManagement.BLL.ModelVM;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Entities;
using CropManagement.DAL.Repo.Abstraction;

namespace CropManagement.BLL.Service.Impelementation
{
    public class DistributionService : IDistributionService
    {
        private readonly IDistributionRepo _repo;

        // Dependency Injection (registered in Program.cs)
        public DistributionService(IDistributionRepo repo)
        {
            _repo = repo;
        }

        public async Task<List<DistributionListVM>> GetAllAsync()
        {
            var list = await _repo.GetAllWithDetailsAsync();
            return list.Select(ToListVM).ToList();
        }

        public async Task<DistributionListVM?> GetDetailsAsync(int id)
        {
            var d = await _repo.GetWithDetailsAsync(id);
            return d == null ? null : ToListVM(d);
        }

        public async Task<DistributionVM?> GetByIdAsync(int id)
        {
            var d = await _repo.GetByIdAsync(id);
            if (d == null) return null;
            return new DistributionVM
            {
                Id = d.ID,
                HarvestRecordId = d.HarvestRecordId,
                DistributorId = d.DistributorId,
                Quantity = d.Quantity,
                Date = d.Date,
                ImageName = d.ImageName
            };
        }

        public async Task<List<LookupItemVM>> GetHarvestOptionsAsync()
        {
            var harvests = await _repo.GetHarvestsWithDistributionsAsync();

            return harvests.Select(h =>
            {
                var distributed = h.Distributions?.Sum(x => x.Quantity) ?? 0;
                var remaining = h.Quantity - distributed;
                return new LookupItemVM
                {
                    Id = h.ID,
                    Text = $"{h.Crop?.CropType} | {h.HarvestDate:yyyy-MM-dd} | Total {h.Quantity:0.##} {h.Unit} | Remaining {remaining:0.##} {h.Unit}"
                };
            }).ToList();
        }

        public async Task<List<LookupItemVM>> GetDistributorOptionsAsync()
        {
            var list = await _repo.GetDistributorsAsync();
            return list.Select(d => new LookupItemVM
            {
                Id = d.ID,
                Text = d.Name + " (" + d.Type + ")"
            }).ToList();
        }

        public async Task<(bool Success, string? Error)> CreateAsync(DistributionVM vm)
        {
            if (!RecordImageCatalog.IsAllowed("Distribution", vm.ImageName))
                return (false, "Choose a distribution image from the available options.");

            var error = await ValidateAsync(vm, excludeId: null);
            if (error != null) return (false, error);

            await _repo.AddAsync(new Distribution
            {
                HarvestRecordId = vm.HarvestRecordId,
                DistributorId = vm.DistributorId,
                Quantity = vm.Quantity,
                Date = vm.Date,
                ImageName = vm.ImageName
            });
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> UpdateAsync(DistributionVM vm)
        {
            if (!RecordImageCatalog.IsAllowed("Distribution", vm.ImageName))
                return (false, "Choose a distribution image from the available options.");

            var existing = await _repo.GetByIdAsync(vm.Id);
            if (existing == null) return (false, "Distribution not found.");

            var error = await ValidateAsync(vm, excludeId: vm.Id);
            if (error != null) return (false, error);

            existing.HarvestRecordId = vm.HarvestRecordId;
            existing.DistributorId = vm.DistributorId;
            existing.Quantity = vm.Quantity;
            existing.Date = vm.Date;
            existing.ImageName = vm.ImageName;
            await _repo.SaveChangesAsync();
            return (true, null);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var d = await _repo.GetByIdAsync(id);
            if (d == null) return false;
            await _repo.RemoveAsync(d);
            return true;
        }

        private static DistributionListVM ToListVM(Distribution d)
        {
            var total = d.HarvestRecord.Quantity;
            var distributed = d.HarvestRecord.Distributions?.Sum(x => x.Quantity) ?? 0;
            return new DistributionListVM
            {
                Id = d.ID,
                HarvestRecordId = d.HarvestRecordId,
                DistributorId = d.DistributorId,
                CropName = d.HarvestRecord.Crop?.CropType.ToString() ?? "-",
                FarmName = d.HarvestRecord.Crop?.Farm?.Name ?? "-",
                DistributorName = d.Distributor?.Name ?? "-",
                DistributorType = d.Distributor?.Type.ToString() ?? "-",
                DistributorContact = d.Distributor?.Contact ?? "-",
                Quantity = d.Quantity,
                Unit = d.HarvestRecord.Unit,
                Date = d.Date,
                HarvestTotal = total,
                HarvestRemaining = total - distributed,
                ImageName = d.ImageName
            };
        }

        // Business rule: you can never distribute more than what was harvested
        private async Task<string?> ValidateAsync(DistributionVM vm, int? excludeId)
        {
            var harvest = await _repo.GetHarvestAsync(vm.HarvestRecordId);
            if (harvest == null) return "Harvest record not found.";

            if (!await _repo.DistributorExistsAsync(vm.DistributorId))
                return "Distributor not found.";

            var alreadyDistributed = await _repo.SumDistributedAsync(vm.HarvestRecordId, excludeId);
            var remaining = harvest.Quantity - alreadyDistributed;

            if (vm.Quantity > remaining)
                return $"Over-distribution! Only {remaining:0.##} {harvest.Unit} remaining for this harvest.";

            return null;
        }
    }
}

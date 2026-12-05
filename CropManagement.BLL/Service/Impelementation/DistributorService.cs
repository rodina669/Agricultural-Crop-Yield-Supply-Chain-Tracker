using CropManagement.BLL.ModelVM;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Entities;
using CropManagement.DAL.Repo.Abstraction;

namespace CropManagement.BLL.Service.Impelementation
{
    public class DistributorService : IDistributorService
    {
        private readonly IDistributorRepo _repo;

        // Dependency Injection (registered in Program.cs)
        public DistributorService(IDistributorRepo repo)
        {
            _repo = repo;
        }

        public async Task<List<DistributorVM>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(d => new DistributorVM
            {
                Id = d.ID,
                Name = d.Name,
                Type = d.Type,
                Contact = d.Contact,
                ImageName = d.ImageName
            }).ToList();
        }

        public async Task<DistributorVM?> GetByIdAsync(int id)
        {
            var d = await _repo.GetByIdAsync(id);
            if (d == null) return null;
            return new DistributorVM { Id = d.ID, Name = d.Name, Type = d.Type, Contact = d.Contact, ImageName = d.ImageName };
        }

        public async Task<DistributorDetailsVM?> GetDetailsAsync(int id)
        {
            var d = await _repo.GetDetailsAsync(id);
            if (d == null) return null;

            return new DistributorDetailsVM
            {
                Id = d.ID,
                Name = d.Name,
                Type = d.Type,
                Contact = d.Contact,
                ImageName = d.ImageName,
                Distributions = (d.Distributions ?? new List<Distribution>())
                    .Select(x => new DistributionRowVM
                    {
                        CropName = x.HarvestRecord?.Crop?.CropType.ToString() ?? "-",
                        Quantity = x.Quantity,
                        Unit = x.HarvestRecord?.Unit ?? "",
                        Date = x.Date
                    }).ToList()
            };
        }

        public async Task<(bool Success, string? Error)> CreateAsync(DistributorVM vm)
        {
            if (!RecordImageCatalog.IsAllowed("Distributor", vm.ImageName))
                return (false, "Choose a distributor image from the available options.");

            await _repo.AddAsync(new Distributor
            {
                Name = vm.Name,
                Type = vm.Type!.Value,
                Contact = vm.Contact,
                ImageName = vm.ImageName
            });
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> UpdateAsync(DistributorVM vm)
        {
            if (!RecordImageCatalog.IsAllowed("Distributor", vm.ImageName))
                return (false, "Choose a distributor image from the available options.");

            var existing = await _repo.GetByIdAsync(vm.Id);
            if (existing == null) return (false, "Distributor not found.");

            existing.Name = vm.Name;
            existing.Type = vm.Type!.Value;
            existing.Contact = vm.Contact;
            existing.ImageName = vm.ImageName;
            await _repo.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> DeleteAsync(int id)
        {
            var distributor = await _repo.GetByIdAsync(id, includeDistributions: true);
            if (distributor == null) return (false, "Distributor not found.");

            if (distributor.Distributions != null && distributor.Distributions.Any())
                return (false, "Cannot delete this distributor because it has distributions.");

            await _repo.RemoveAsync(distributor);
            return (true, null);
        }
    }
}

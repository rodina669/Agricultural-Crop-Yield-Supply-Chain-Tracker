using CropManagement.DAL.Entities;

namespace CropManagement.DAL.Repo.Abstraction
{
    public interface IDistributorRepo
    {
        Task<List<Distributor>> GetAllAsync();
        // tracked entity (used by Edit / Delete)
        Task<Distributor?> GetByIdAsync(int id, bool includeDistributions = false);
        // read-only, with Distributions -> HarvestRecord -> Crop
        Task<Distributor?> GetDetailsAsync(int id);
        Task AddAsync(Distributor distributor);
        Task SaveChangesAsync();
        Task RemoveAsync(Distributor distributor);
    }
}

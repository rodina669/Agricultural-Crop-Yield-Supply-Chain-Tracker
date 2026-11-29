using CropManagement.DAL.Entities;

namespace CropManagement.DAL.Repo.Abstraction
{
    public interface IDistributionRepo
    {
        Task<List<Distribution>> GetAllWithDetailsAsync();
        Task<Distribution?> GetWithDetailsAsync(int id);
        // tracked entity (used by Edit / Delete)
        Task<Distribution?> GetByIdAsync(int id);
        Task<List<HarvestRecord>> GetHarvestsWithDistributionsAsync();
        Task<List<Distributor>> GetDistributorsAsync();
        Task<HarvestRecord?> GetHarvestAsync(int harvestId);
        Task<bool> DistributorExistsAsync(int distributorId);
        Task<decimal> SumDistributedAsync(int harvestId, int? excludeDistributionId);
        Task AddAsync(Distribution distribution);
        Task SaveChangesAsync();
        Task RemoveAsync(Distribution distribution);
    }
}

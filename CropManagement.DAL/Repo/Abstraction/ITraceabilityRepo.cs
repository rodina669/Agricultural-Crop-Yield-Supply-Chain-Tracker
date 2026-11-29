using CropManagement.DAL.Entities;

namespace CropManagement.DAL.Repo.Abstraction
{
    public interface ITraceabilityRepo
    {
        Task<List<HarvestRecord>> GetAllHarvestsAsync();
        Task<HarvestRecord?> GetHarvestTraceAsync(int harvestId);
    }
}

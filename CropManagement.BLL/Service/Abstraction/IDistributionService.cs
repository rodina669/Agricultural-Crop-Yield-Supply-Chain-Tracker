using CropManagement.BLL.ModelVM;

namespace CropManagement.BLL.Service.Abstraction
{
    public interface IDistributionService
    {
        Task<List<DistributionListVM>> GetAllAsync();
        Task<DistributionListVM?> GetDetailsAsync(int id);
        Task<DistributionVM?> GetByIdAsync(int id);
        Task<List<LookupItemVM>> GetHarvestOptionsAsync();
        Task<List<LookupItemVM>> GetDistributorOptionsAsync();
        Task<(bool Success, string? Error)> CreateAsync(DistributionVM vm);
        Task<(bool Success, string? Error)> UpdateAsync(DistributionVM vm);
        Task<bool> DeleteAsync(int id);
    }
}

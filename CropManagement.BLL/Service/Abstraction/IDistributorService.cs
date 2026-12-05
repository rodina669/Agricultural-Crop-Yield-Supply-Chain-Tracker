using CropManagement.BLL.ModelVM;

namespace CropManagement.BLL.Service.Abstraction
{
    public interface IDistributorService
    {
        Task<List<DistributorVM>> GetAllAsync();
        Task<DistributorVM?> GetByIdAsync(int id);
        Task<DistributorDetailsVM?> GetDetailsAsync(int id);
        Task<(bool Success, string? Error)> CreateAsync(DistributorVM vm);
        Task<(bool Success, string? Error)> UpdateAsync(DistributorVM vm);
        Task<(bool Success, string? Error)> DeleteAsync(int id);
    }
}
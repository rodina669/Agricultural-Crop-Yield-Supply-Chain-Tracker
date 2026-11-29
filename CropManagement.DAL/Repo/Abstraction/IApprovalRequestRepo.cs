using CropManagement.DAL.Entities;

namespace CropManagement.DAL.Repo.Abstraction
{
    public interface IApprovalRequestRepo
    {
        Task<List<ApprovalRequest>> GetAllPendingAsync();
        Task<List<ApprovalRequest>> GetByMakerIdAsync(string makerUserId);
        Task<ApprovalRequest?> GetByIdAsync(int id);
        Task AddAsync(ApprovalRequest request);
        Task UpdateAsync(ApprovalRequest request);
    }
}

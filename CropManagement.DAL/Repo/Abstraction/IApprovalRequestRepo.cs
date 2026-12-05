using CropManagement.DAL.Entities;

namespace CropManagement.DAL.Repo.Abstraction
{
    public interface IApprovalRequestRepo
    {
        Task<bool> HasPendingAsync(string entityName, int entityId);
        Task<int> CountPendingAsync(string entityName);
        Task<List<ApprovalRequest>> GetByEntityAsync(string entityName);
        Task<ApprovalRequest?> GetByIdAsync(int id);
        Task AddAsync(ApprovalRequest request);
        Task UpdateAsync(ApprovalRequest request);
    }
}

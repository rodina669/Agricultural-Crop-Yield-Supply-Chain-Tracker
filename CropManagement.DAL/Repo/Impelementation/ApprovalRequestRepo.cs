using CropManagement.DAL.Database;
using CropManagement.DAL.Entities;
using CropManagement.DAL.Enums;
using CropManagement.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.DAL.Repo.Impelementation
{
    public class ApprovalRequestRepo : IApprovalRequestRepo
    {
        private readonly CropManagementDbContext _context;

        public ApprovalRequestRepo(CropManagementDbContext context)
        {
            _context = context;
        }

        public Task<bool> HasPendingAsync(string entityName, int entityId)
        {
            return _context.ApprovalRequests
                .AnyAsync(request => request.Status == ApprovalStatus.Pending
                    && request.EntityName == entityName
                    && request.EntityId == entityId);
        }

        public Task<int> CountPendingAsync(string entityName)
        {
            return _context.ApprovalRequests
                .CountAsync(request => request.Status == ApprovalStatus.Pending
                    && request.EntityName == entityName);
        }

        public Task<List<ApprovalRequest>> GetByEntityAsync(string entityName)
        {
            return _context.ApprovalRequests
                .AsNoTracking()
                .Where(request => request.EntityName == entityName)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<ApprovalRequest?> GetByIdAsync(int id)
        {
            return await _context.ApprovalRequests.FindAsync(id);
        }

        public async Task AddAsync(ApprovalRequest request)
        {
            await _context.ApprovalRequests.AddAsync(request);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ApprovalRequest request)
        {
            _context.ApprovalRequests.Update(request);
            await _context.SaveChangesAsync();
        }
    }
}

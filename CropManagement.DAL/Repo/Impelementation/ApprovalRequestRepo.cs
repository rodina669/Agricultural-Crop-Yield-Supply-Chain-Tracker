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

        public async Task<List<ApprovalRequest>> GetAllPendingAsync()
        {
            return await _context.ApprovalRequests
                .Where(r => r.Status == ApprovalStatus.Pending)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<ApprovalRequest>> GetByMakerIdAsync(string makerUserId)
        {
            return await _context.ApprovalRequests
                .Where(r => r.MakerUserId == makerUserId)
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

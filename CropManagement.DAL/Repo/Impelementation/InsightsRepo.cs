using CropManagement.DAL.Database;
using CropManagement.DAL.Entities;
using CropManagement.DAL.Enums;
using CropManagement.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.DAL.Repo.Impelementation
{
    public class InsightsRepo : IInsightsRepo
    {
        private readonly CropManagementDbContext _context;

        public InsightsRepo(CropManagementDbContext context)
        {
            _context = context;
        }

        public async Task<List<Crop>> GetOpenCropsAsync()
            => await _context.Crops
                .Include(c => c.Farm)
                .AsNoTracking()
                .Where(c => c.GrowthStage != GrowthStage.Harvested)
                .ToListAsync();

        public async Task<List<HarvestRecord>> GetHarvestsWithDistributionsAsync()
            => await _context.HarvestRecords
                .Include(h => h.Crop).ThenInclude(c => c.Farm)
                .Include(h => h.Distributions)
                .AsNoTracking()
                .ToListAsync();

        public async Task<bool> NotificationExistsAsync(string userId, string title, string message, DateTime sinceUtc)
            => await _context.Notifications.AnyAsync(n =>
                n.RecipientUserId == userId &&
                n.Title == title &&
                n.Message == message &&
                n.CreatedOn >= sinceUtc);

        public async Task AddNotificationsAsync(IEnumerable<Notification> notifications)
        {
            _context.Notifications.AddRange(notifications);
            await _context.SaveChangesAsync();
        }
    }
}

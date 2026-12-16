using CropManagement.DAL.Entities;

namespace CropManagement.DAL.Repo.Abstraction
{
    public interface IInsightsRepo
    {
        /// <summary>Crops that are not harvested yet (with their farm).</summary>
        Task<List<Crop>> GetOpenCropsAsync();

        /// <summary>All harvest records with their crop and distributions.</summary>
        Task<List<HarvestRecord>> GetHarvestsWithDistributionsAsync();

        Task<bool> NotificationExistsAsync(string userId, string title, string message, DateTime sinceUtc);

        Task AddNotificationsAsync(IEnumerable<Notification> notifications);
    }
}

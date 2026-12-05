using CropManagement.BLL.Interfaces;
using CropManagement.PL.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace CropManagement.PL.Services
{
    public class SignalRNotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public SignalRNotificationService(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task PushToUsersAsync(IEnumerable<string> userIds, string title, string message)
        {
            try
            {
                foreach (var userId in userIds.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct())
                {
                    await _hubContext.Clients.Group($"User_{userId}")
                        .SendAsync("ReceiveNotification", new
                        {
                            title,
                            message,
                            createdOn = DateTime.Now.ToString("HH:mm")
                        });
                }
            }
            catch (Exception ex)
            {
                // A failed live push must never break the request that triggered it.
                Console.WriteLine($"[SignalR] push failed: {ex.Message}");
            }
        }

        public async Task PushDashboardChangedAsync()
        {
            try
            {
                await _hubContext.Clients.Group("Role_Admin").SendAsync("dashboardUpdated");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SignalR] dashboard push failed: {ex.Message}");
            }
        }
    }
}

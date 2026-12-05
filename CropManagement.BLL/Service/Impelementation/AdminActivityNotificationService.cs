using CropManagement.DAL.Database;
using CropManagement.DAL.Entities;
using CropManagement.BLL.Interfaces;
using CropManagement.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Identity;

namespace CropManagement.BLL.Service.Impelementation
{
    public class AdminActivityNotificationService : IAdminActivityNotificationService
    {
        private readonly CropManagementDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly INotificationService _notifier;

        public AdminActivityNotificationService(
            CropManagementDbContext context,
            UserManager<ApplicationUser> userManager,
            INotificationService notifier)
        {
            _context = context;
            _userManager = userManager;
            _notifier = notifier;
        }

        public async Task NotifyEmployeeChangeAsync(string entityName, string action, string? employeeName)
        {
            var administrators = await _userManager.GetUsersInRoleAsync("Admin");
            if (administrators.Count == 0)
                return;

            var actor = string.IsNullOrWhiteSpace(employeeName) ? "An employee" : employeeName;
            var actionLabel = action switch
            {
                "created" => "record added",
                "updated" => "record updated",
                "deleted" => "record deleted",
                _ => throw new ArgumentOutOfRangeException(nameof(action), action, "Unsupported employee activity.")
            };

            _context.Notifications.AddRange(administrators.Select(admin => new Notification
            {
                RecipientUserId = admin.Id,
                Title = actionLabel,
                Message = $"{actor} {action} a {entityName} record.",
                CreatedOn = DateTime.UtcNow
            }));

            await _context.SaveChangesAsync();

            // Live push to every admin + refresh an open dashboard
            await _notifier.PushToUsersAsync(
                administrators.Select(admin => admin.Id),
                actionLabel,
                $"{actor} {action} a {entityName} record.");
            await _notifier.PushDashboardChangedAsync();
        }
    }
}

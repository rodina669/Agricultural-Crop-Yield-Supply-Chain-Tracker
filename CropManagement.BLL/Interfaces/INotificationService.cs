namespace CropManagement.BLL.Interfaces
{
    /// <summary>
    /// Real-time (SignalR) push only. Saving the Notification rows is still done
    /// by the services that create them, so nothing is stored twice.
    /// </summary>
    public interface INotificationService
    {
        Task PushToUsersAsync(IEnumerable<string> userIds, string title, string message);
        Task PushDashboardChangedAsync();
    }
}

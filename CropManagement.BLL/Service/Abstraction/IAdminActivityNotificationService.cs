namespace CropManagement.BLL.Service.Abstraction
{
    public interface IAdminActivityNotificationService
    {
        Task NotifyEmployeeChangeAsync(string entityName, string action, string? employeeName);
    }
}

namespace CropManagement.BLL.Service.Abstraction
{
    public interface IEmailService
    {
        Task SendAsync(string to, string subject, string body);
    }
}

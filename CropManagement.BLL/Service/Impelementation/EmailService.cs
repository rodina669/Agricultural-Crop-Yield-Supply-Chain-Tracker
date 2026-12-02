using CropManagement.BLL.Service.Abstraction;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace CropManagement.BLL.Service.Impelementation
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendAsync(string to, string subject, string body)
        {
            var host = _configuration["Email:SmtpHost"];
            var portText = _configuration["Email:SmtpPort"];
            var from = _configuration["Email:From"];
            var username = _configuration["Email:Username"];
            var password = _configuration["Email:Password"];

            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(portText)
                || string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(username)
                || string.IsNullOrWhiteSpace(password))
            {
                // Email not configured (dev machine): skip silently instead of breaking the request.
                return;
            }

            try
            {
                using var client = new SmtpClient(host, int.Parse(portText))
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(username, password)
                };
                using var message = new MailMessage(from, to, subject, body);
                await client.SendMailAsync(message);
            }
            catch (Exception ex)
            {
                // A failed email must never fail user creation / blocking.
                Console.WriteLine($"[Email] failed: {ex.Message}");
            }
        }
    }
}

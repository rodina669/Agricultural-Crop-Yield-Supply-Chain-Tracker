using CropManagement.BLL.Service.Abstraction;
using CropManagement.BLL.Settings;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace CropManagement.BLL.Service.Impelementation
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendAsync(string to, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(_settings.Host) || _settings.Port <= 0
                || string.IsNullOrWhiteSpace(_settings.Username) || string.IsNullOrWhiteSpace(_settings.Password))
            {
                return;
            }

            try
            {
                var message = new MimeMessage();
                var fromName = string.IsNullOrWhiteSpace(_settings.FromName) ? "Crop Management" : _settings.FromName;
                message.From.Add(new MailboxAddress(fromName, _settings.Username));
                message.To.Add(MailboxAddress.Parse(to));
                message.Subject = subject;

                var heading = subject.StartsWith("AgriChain - ", StringComparison.OrdinalIgnoreCase)
                    ? subject.Substring("AgriChain - ".Length)
                    : subject;
                var html = body.Contains(EmailTemplate.Marker) ? body : EmailTemplate.Wrap(heading, body);

                var builder = new BodyBuilder
                {
                    HtmlBody = html
                };
                message.Body = builder.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_settings.Username, _settings.Password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Email] failed: {ex.Message}");
            }
        }
    }
}

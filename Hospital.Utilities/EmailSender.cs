using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace Hospital.Utilities
{
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;

        public EmailSender(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var host = _configuration["Email:Smtp:Host"];
            var from = _configuration["Email:From"];
            var portValue = _configuration["Email:Smtp:Port"];
            var sslValue = _configuration["Email:Smtp:EnableSsl"];
            var username = _configuration["Email:Smtp:Username"];
            var password = _configuration["Email:Smtp:Password"];

            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from) ||
                !int.TryParse(portValue, out var port) || port is < 1 or > 65535 ||
                !bool.TryParse(sslValue, out var enableSsl))
            {
                throw new InvalidOperationException(
                    "Email delivery is not configured. Set Email:From and valid Email:Smtp:Host, Port, and EnableSsl values.");
            }

            if (string.IsNullOrWhiteSpace(username) != string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Both Email:Smtp:Username and Email:Smtp:Password must be configured together.");
            }

            if (!string.IsNullOrWhiteSpace(username) && !enableSsl)
            {
                throw new InvalidOperationException("SMTP authentication requires Email:Smtp:EnableSsl to be true.");
            }

            using var message = new MailMessage(from, email, subject, htmlMessage)
            {
                IsBodyHtml = true
            };
            using var client = new SmtpClient(host, port)
            {
                EnableSsl = enableSsl
            };

            if (!string.IsNullOrWhiteSpace(username))
            {
                client.Credentials = new NetworkCredential(username, password);
            }

            await client.SendMailAsync(message);
        }
    }
}

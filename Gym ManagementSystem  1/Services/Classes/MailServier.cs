using Gym_ManagementSystem__1.MailHelpers;
using Gym_ManagementSystem__1.Services.InterFaces;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;

namespace Gym_ManagementSystem__1.Services.Classes
{
    public class MailServier : IMailService
    {
        private readonly MailSettings _settings;
        public MailServier(IOptions<MailSettings> option) => _settings = option.Value;

      
        public async Task SendEmail(Email emil)
        {
            //Build The maessage from to subject html Body
            var mail = new MimeMessage { Subject = emil.Subject };
            mail.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Email));
            mail.To.Add(MailboxAddress.Parse(emil.To));
            mail.Body = new TextPart("html") { Text = emil.Body };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_settings.Host, _settings.Port, MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_settings.Email, _settings.Password);
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);

        }
    }
}

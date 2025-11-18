using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using NotificationService.Domain.Entities;
using NotificationService.Infrastructure.Settings;

namespace NotificationService.Infrastructure.Services.Channels;

public class EmailNotificationChannel : INotificationChannel
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailNotificationChannel> _logger;

    public EmailNotificationChannel(
        IOptions<EmailSettings> settings,
        ILogger<EmailNotificationChannel> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<bool> SendAsync(NotificationMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrEmpty(message.Recipient.Email))
            {
                _logger.LogWarning("Email address is missing for notification {NotificationId}", message.Id);
                return false;
            }

            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress(_settings.FromName, _settings.FromEmail));
            emailMessage.To.Add(new MailboxAddress(message.Recipient.UserId, message.Recipient.Email));
            emailMessage.Subject = message.Content.Title;

            var bodyBuilder = new BodyBuilder
            {
                TextBody = message.Content.Body,
                HtmlBody = $"<html><body><h2>{message.Content.Title}</h2><p>{message.Content.Body}</p></body></html>"
            };
            emailMessage.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(_settings.SmtpServer, _settings.SmtpPort, 
                _settings.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None, 
                cancellationToken);
            
            await client.AuthenticateAsync(_settings.Username, _settings.Password, cancellationToken);
            await client.SendAsync(emailMessage, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);

            _logger.LogInformation("Email sent successfully to {Email}", message.Recipient.Email);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email notification {NotificationId}", message.Id);
            return false;
        }
    }
}

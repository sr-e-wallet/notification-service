using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationService.Domain.Entities;
using NotificationService.Infrastructure.Settings;

namespace NotificationService.Infrastructure.Services.Channels;

public class FirebaseNotificationChannel : INotificationChannel
{
    private readonly FirebaseSettings _settings;
    private readonly ILogger<FirebaseNotificationChannel> _logger;
    private readonly FirebaseMessaging _messaging;

    public FirebaseNotificationChannel(
        IOptions<FirebaseSettings> settings,
        ILogger<FirebaseNotificationChannel> logger)
    {
        _settings = settings.Value;
        _logger = logger;

        if (FirebaseApp.DefaultInstance == null && !string.IsNullOrEmpty(_settings.CredentialPath))
        {
            FirebaseApp.Create(new AppOptions
            {
                Credential = GoogleCredential.FromFile(_settings.CredentialPath),
                ProjectId = _settings.ProjectId
            });
        }

        _messaging = FirebaseMessaging.DefaultInstance;
    }

    public async Task<bool> SendAsync(NotificationMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrEmpty(message.Recipient.DeviceToken))
            {
                _logger.LogWarning("Device token is missing for notification {NotificationId}", message.Id);
                return false;
            }

            var firebaseMessage = new Message
            {
                Token = message.Recipient.DeviceToken,
                Notification = new Notification
                {
                    Title = message.Content.Title,
                    Body = message.Content.Body
                },
                Data = message.Content.Data
            };

            var response = await _messaging.SendAsync(firebaseMessage, cancellationToken);
            _logger.LogInformation("Firebase notification sent successfully. Message ID: {MessageId}", response);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send Firebase notification {NotificationId}", message.Id);
            return false;
        }
    }
}

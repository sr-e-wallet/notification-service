using Microsoft.Extensions.Logging;
using NotificationService.Application.Interfaces;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Repositories;
using NotificationService.Infrastructure.Services.Channels;

namespace NotificationService.Infrastructure.Services;

public class NotificationSender : INotificationSender
{
    private readonly INotificationMessageRepository _repository;
    private readonly ILogger<NotificationSender> _logger;
    private readonly Dictionary<NotificationChannel, INotificationChannel> _channels;

    public NotificationSender(
        INotificationMessageRepository repository,
        ILogger<NotificationSender> logger,
        FirebaseNotificationChannel firebaseChannel,
        EmailNotificationChannel emailChannel,
        SmsNotificationChannel smsChannel)
    {
        _repository = repository;
        _logger = logger;
        
        _channels = new Dictionary<NotificationChannel, INotificationChannel>
        {
            { NotificationChannel.Firebase, firebaseChannel },
            { NotificationChannel.Email, emailChannel },
            { NotificationChannel.SMS, smsChannel }
            // WebSocket is handled separately via SignalR
        };
    }

    public async Task SendAsync(NotificationMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Sending notification {NotificationId} via {Channel}", 
                message.Id, message.Channel);

            if (!_channels.TryGetValue(message.Channel, out var channel))
            {
                _logger.LogWarning("Channel {Channel} not found for notification {NotificationId}", 
                    message.Channel, message.Id);
                message.MarkAsFailed($"Channel {message.Channel} not supported");
                await _repository.UpdateAsync(message, cancellationToken);
                return;
            }

            var success = await channel.SendAsync(message, cancellationToken);
            
            if (success)
            {
                message.MarkAsSent();
                _logger.LogInformation("Notification {NotificationId} sent successfully", message.Id);
            }
            else
            {
                message.MarkAsFailed("Failed to send notification");
                _logger.LogWarning("Notification {NotificationId} failed to send", message.Id);
            }

            await _repository.UpdateAsync(message, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending notification {NotificationId}", message.Id);
            message.MarkAsFailed(ex.Message);
            await _repository.UpdateAsync(message, cancellationToken);
        }
    }
}

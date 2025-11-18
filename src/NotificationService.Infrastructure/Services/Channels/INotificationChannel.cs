using NotificationService.Domain.Entities;

namespace NotificationService.Infrastructure.Services.Channels;

public interface INotificationChannel
{
    Task<bool> SendAsync(NotificationMessage message, CancellationToken cancellationToken = default);
}

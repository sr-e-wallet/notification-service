using NotificationService.Domain.Entities;

namespace NotificationService.Application.Interfaces;

public interface INotificationSender
{
    Task SendAsync(NotificationMessage message, CancellationToken cancellationToken = default);
}

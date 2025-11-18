using NotificationService.Domain.Common;
using NotificationService.Domain.Enums;

namespace NotificationService.Domain.Events;

public class NotificationCreatedEvent : IDomainEvent
{
    public string NotificationId { get; }
    public NotificationType Type { get; }
    public NotificationChannel Channel { get; }
    public DateTime OccurredOn { get; }

    public NotificationCreatedEvent(string notificationId, NotificationType type, NotificationChannel channel)
    {
        NotificationId = notificationId;
        Type = type;
        Channel = channel;
        OccurredOn = DateTime.UtcNow;
    }
}

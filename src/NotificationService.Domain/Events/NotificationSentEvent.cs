using NotificationService.Domain.Common;
using NotificationService.Domain.Enums;

namespace NotificationService.Domain.Events;

public class NotificationSentEvent : IDomainEvent
{
    public string NotificationId { get; }
    public NotificationChannel Channel { get; }
    public string UserId { get; }
    public DateTime OccurredOn { get; }

    public NotificationSentEvent(string notificationId, NotificationChannel channel, string userId)
    {
        NotificationId = notificationId;
        Channel = channel;
        UserId = userId;
        OccurredOn = DateTime.UtcNow;
    }
}

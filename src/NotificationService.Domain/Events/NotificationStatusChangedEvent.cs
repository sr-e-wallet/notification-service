using NotificationService.Domain.Common;
using NotificationService.Domain.Enums;

namespace NotificationService.Domain.Events;

public class NotificationStatusChangedEvent : IDomainEvent
{
    public string NotificationId { get; }
    public NotificationStatus NewStatus { get; }
    public DateTime OccurredOn { get; }

    public NotificationStatusChangedEvent(string notificationId, NotificationStatus newStatus)
    {
        NotificationId = notificationId;
        NewStatus = newStatus;
        OccurredOn = DateTime.UtcNow;
    }
}

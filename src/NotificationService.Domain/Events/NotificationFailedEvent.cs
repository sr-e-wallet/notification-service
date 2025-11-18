using NotificationService.Domain.Common;
using NotificationService.Domain.Enums;

namespace NotificationService.Domain.Events;

public class NotificationFailedEvent : IDomainEvent
{
    public string NotificationId { get; }
    public NotificationChannel Channel { get; }
    public string ErrorMessage { get; }
    public DateTime OccurredOn { get; }

    public NotificationFailedEvent(string notificationId, NotificationChannel channel, string errorMessage)
    {
        NotificationId = notificationId;
        Channel = channel;
        ErrorMessage = errorMessage;
        OccurredOn = DateTime.UtcNow;
    }
}

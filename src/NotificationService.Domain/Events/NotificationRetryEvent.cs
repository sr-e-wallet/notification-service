using NotificationService.Domain.Common;

namespace NotificationService.Domain.Events;

public class NotificationRetryEvent : IDomainEvent
{
    public string NotificationId { get; }
    public int RetryCount { get; }
    public int MaxRetryCount { get; }
    public DateTime OccurredOn { get; }

    public NotificationRetryEvent(string notificationId, int retryCount, int maxRetryCount)
    {
        NotificationId = notificationId;
        RetryCount = retryCount;
        MaxRetryCount = maxRetryCount;
        OccurredOn = DateTime.UtcNow;
    }
}

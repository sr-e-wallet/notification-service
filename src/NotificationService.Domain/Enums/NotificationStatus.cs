namespace NotificationService.Domain.Enums;

public enum NotificationStatus
{
    Created = 0,
    Pending = 1,
    Sent = 2,
    Failed = 3,
    Retry = 4,
    Cancelled = 5
}

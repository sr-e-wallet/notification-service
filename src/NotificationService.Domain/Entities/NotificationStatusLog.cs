using NotificationService.Domain.Enums;

namespace NotificationService.Domain.Entities;

public class NotificationStatusLog
{
    public NotificationStatus Status { get; private set; }
    public string Message { get; private set; }
    public DateTime Timestamp { get; private set; }

    private NotificationStatusLog()
    {
        Message = string.Empty;
    }

    public NotificationStatusLog(NotificationStatus status, string message)
    {
        Status = status;
        Message = message;
        Timestamp = DateTime.UtcNow;
    }
}

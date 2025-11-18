using NotificationService.Domain.Common;
using NotificationService.Domain.Enums;
using NotificationService.Domain.ValueObjects;
using NotificationService.Domain.Events;

namespace NotificationService.Domain.Entities;

public class NotificationMessage : Entity
{
    public NotificationType Type { get; private set; }
    public NotificationChannel Channel { get; private set; }
    public Recipient Recipient { get; private set; }
    public NotificationContent Content { get; private set; }
    public NotificationStatus Status { get; private set; }
    public int RetryCount { get; private set; }
    public int MaxRetryCount { get; private set; }
    public DateTime? ScheduledAt { get; private set; }
    public DateTime? SentAt { get; private set; }
    public string? ErrorMessage { get; private set; }
    public Dictionary<string, string> Metadata { get; private set; }

    private readonly List<NotificationStatusLog> _statusLogs = new();
    public IReadOnlyCollection<NotificationStatusLog> StatusLogs => _statusLogs.AsReadOnly();

    private NotificationMessage()
    {
        Recipient = null!;
        Content = null!;
        Metadata = new Dictionary<string, string>();
    }

    public NotificationMessage(
        NotificationType type,
        NotificationChannel channel,
        Recipient recipient,
        NotificationContent content,
        DateTime? scheduledAt = null,
        int maxRetryCount = 3,
        Dictionary<string, string>? metadata = null)
    {
        Type = type;
        Channel = channel;
        Recipient = recipient;
        Content = content;
        Status = NotificationStatus.Created;
        RetryCount = 0;
        MaxRetryCount = maxRetryCount;
        ScheduledAt = scheduledAt;
        Metadata = metadata ?? new Dictionary<string, string>();

        AddStatusLog(NotificationStatus.Created, "Notification created");
        AddDomainEvent(new NotificationCreatedEvent(Id, Type, Channel));
    }

    public void MarkAsPending()
    {
        if (Status != NotificationStatus.Created && Status != NotificationStatus.Retry)
            throw new InvalidOperationException($"Cannot mark as pending from status {Status}");

        Status = NotificationStatus.Pending;
        SetUpdatedAt();
        AddStatusLog(NotificationStatus.Pending, "Marked as pending for sending");
        AddDomainEvent(new NotificationStatusChangedEvent(Id, Status));
    }

    public void MarkAsSent()
    {
        if (Status != NotificationStatus.Pending)
            throw new InvalidOperationException($"Cannot mark as sent from status {Status}");

        Status = NotificationStatus.Sent;
        SentAt = DateTime.UtcNow;
        SetUpdatedAt();
        AddStatusLog(NotificationStatus.Sent, "Successfully sent");
        AddDomainEvent(new NotificationSentEvent(Id, Channel, Recipient.UserId));
    }

    public void MarkAsFailed(string errorMessage)
    {
        if (Status != NotificationStatus.Pending && Status != NotificationStatus.Retry)
            throw new InvalidOperationException($"Cannot mark as failed from status {Status}");

        Status = NotificationStatus.Failed;
        ErrorMessage = errorMessage;
        SetUpdatedAt();
        AddStatusLog(NotificationStatus.Failed, errorMessage);
        AddDomainEvent(new NotificationFailedEvent(Id, Channel, errorMessage));
    }

    public void MarkForRetry()
    {
        if (Status != NotificationStatus.Failed)
            throw new InvalidOperationException($"Cannot retry from status {Status}");

        if (RetryCount >= MaxRetryCount)
            throw new InvalidOperationException($"Maximum retry count ({MaxRetryCount}) exceeded");

        Status = NotificationStatus.Retry;
        RetryCount++;
        SetUpdatedAt();
        AddStatusLog(NotificationStatus.Retry, $"Retry attempt {RetryCount}/{MaxRetryCount}");
        AddDomainEvent(new NotificationRetryEvent(Id, RetryCount, MaxRetryCount));
    }

    public void Cancel(string reason)
    {
        if (Status == NotificationStatus.Sent)
            throw new InvalidOperationException("Cannot cancel a sent notification");

        Status = NotificationStatus.Cancelled;
        SetUpdatedAt();
        AddStatusLog(NotificationStatus.Cancelled, reason);
    }

    private void AddStatusLog(NotificationStatus status, string message)
    {
        _statusLogs.Add(new NotificationStatusLog(status, message));
    }

    public bool CanRetry()
    {
        return Status == NotificationStatus.Failed && RetryCount < MaxRetryCount;
    }

    public bool IsScheduled()
    {
        return ScheduledAt.HasValue && ScheduledAt.Value > DateTime.UtcNow;
    }
}

using NotificationService.Domain.Enums;

namespace NotificationService.Application.DTOs;

public class NotificationStatisticsDto
{
    public long TotalNotifications { get; set; }
    public long SentNotifications { get; set; }
    public long FailedNotifications { get; set; }
    public long PendingNotifications { get; set; }
    public Dictionary<NotificationChannel, long> NotificationsByChannel { get; set; } = new();
    public Dictionary<NotificationStatus, long> NotificationsByStatus { get; set; } = new();
    public Dictionary<string, long> NotificationsByDate { get; set; } = new();
}

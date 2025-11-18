using MediatR;
using NotificationService.Domain.Enums;

namespace NotificationService.Application.Commands;

public class SendNotificationCommand : IRequest<string>
{
    public NotificationType Type { get; set; }
    public NotificationChannel Channel { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? DeviceToken { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public Dictionary<string, string>? Data { get; set; }
    public DateTime? ScheduledAt { get; set; }
    public Dictionary<string, string>? Metadata { get; set; }
}

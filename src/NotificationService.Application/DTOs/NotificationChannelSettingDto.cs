using NotificationService.Domain.Enums;

namespace NotificationService.Application.DTOs;

public class NotificationChannelSettingDto
{
    public string Id { get; set; } = string.Empty;
    public NotificationChannel Channel { get; set; }
    public bool IsEnabled { get; set; }
    public Dictionary<string, string> Configuration { get; set; } = new();
    public int Priority { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

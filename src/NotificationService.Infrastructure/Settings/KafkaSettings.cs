namespace NotificationService.Infrastructure.Settings;

public class KafkaSettings
{
    public string BootstrapServers { get; set; } = string.Empty;
    public string GroupId { get; set; } = "notification-service";
    public string Topic { get; set; } = "notifications";
}

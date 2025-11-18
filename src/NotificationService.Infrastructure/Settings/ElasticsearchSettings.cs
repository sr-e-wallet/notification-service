namespace NotificationService.Infrastructure.Settings;

public class ElasticsearchSettings
{
    public string Uri { get; set; } = string.Empty;
    public string IndexName { get; set; } = "notification-logs";
}

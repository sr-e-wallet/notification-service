namespace NotificationService.Infrastructure.Settings;

public class RedisSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public int CacheExpirationMinutes { get; set; } = 60;
}

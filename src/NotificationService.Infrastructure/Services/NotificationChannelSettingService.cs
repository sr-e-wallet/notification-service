using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using NotificationService.Application.Interfaces;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Infrastructure.Settings;
using StackExchange.Redis;

namespace NotificationService.Infrastructure.Services;

public class NotificationChannelSettingService : INotificationChannelSettingService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly Domain.Repositories.INotificationChannelSettingRepository _repository;
    private readonly RedisSettings _redisSettings;
    private readonly ILogger<NotificationChannelSettingService> _logger;

    public NotificationChannelSettingService(
        IConnectionMultiplexer redis,
        Domain.Repositories.INotificationChannelSettingRepository repository,
        IOptions<RedisSettings> redisSettings,
        ILogger<NotificationChannelSettingService> logger)
    {
        _redis = redis;
        _repository = repository;
        _redisSettings = redisSettings.Value;
        _logger = logger;
    }

    public async Task<NotificationChannelSetting?> GetChannelSettingAsync(NotificationChannel channel, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"channel_setting:{channel}";
        var db = _redis.GetDatabase();

        // Try to get from Redis cache
        var cachedValue = await db.StringGetAsync(cacheKey);
        if (!cachedValue.IsNullOrEmpty)
        {
            _logger.LogInformation("Channel setting for {Channel} found in cache", channel);
            return JsonConvert.DeserializeObject<NotificationChannelSetting>(cachedValue!);
        }

        // Get from database
        var setting = await _repository.GetByChannelAsync(channel, cancellationToken);
        if (setting != null)
        {
            // Store in Redis cache
            var serialized = JsonConvert.SerializeObject(setting);
            await db.StringSetAsync(cacheKey, serialized, TimeSpan.FromMinutes(_redisSettings.CacheExpirationMinutes));
            _logger.LogInformation("Channel setting for {Channel} cached", channel);
        }

        return setting;
    }

    public async Task<IEnumerable<NotificationChannelSetting>> GetAllChannelSettingsAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }

    public async Task<IEnumerable<NotificationChannelSetting>> GetEnabledChannelsAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetEnabledChannelsAsync(cancellationToken);
    }

    public async Task UpdateChannelSettingAsync(NotificationChannelSetting setting, CancellationToken cancellationToken = default)
    {
        await _repository.UpdateAsync(setting, cancellationToken);

        // Invalidate cache
        var cacheKey = $"channel_setting:{setting.Channel}";
        var db = _redis.GetDatabase();
        await db.KeyDeleteAsync(cacheKey);

        _logger.LogInformation("Channel setting for {Channel} updated and cache invalidated", setting.Channel);
    }
}

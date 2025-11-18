using Microsoft.Extensions.Options;
using MongoDB.Driver;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Repositories;
using NotificationService.Infrastructure.Settings;

namespace NotificationService.Infrastructure.Persistence.Repositories;

public class NotificationChannelSettingRepository : INotificationChannelSettingRepository
{
    private readonly IMongoCollection<NotificationChannelSetting> _collection;

    public NotificationChannelSettingRepository(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _collection = database.GetCollection<NotificationChannelSetting>("channel_settings");
    }

    public async Task<NotificationChannelSetting?> GetByChannelAsync(NotificationChannel channel, CancellationToken cancellationToken = default)
    {
        return await _collection.Find(x => x.Channel == channel).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<NotificationChannelSetting>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _collection.Find(_ => true).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<NotificationChannelSetting>> GetEnabledChannelsAsync(CancellationToken cancellationToken = default)
    {
        return await _collection.Find(x => x.IsEnabled).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(NotificationChannelSetting setting, CancellationToken cancellationToken = default)
    {
        await _collection.InsertOneAsync(setting, cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(NotificationChannelSetting setting, CancellationToken cancellationToken = default)
    {
        await _collection.ReplaceOneAsync(x => x.Channel == setting.Channel, setting, cancellationToken: cancellationToken);
    }

    public async Task DeleteAsync(NotificationChannel channel, CancellationToken cancellationToken = default)
    {
        await _collection.DeleteOneAsync(x => x.Channel == channel, cancellationToken);
    }
}

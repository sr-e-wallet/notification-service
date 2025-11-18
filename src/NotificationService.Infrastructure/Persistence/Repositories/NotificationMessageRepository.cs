using Microsoft.Extensions.Options;
using MongoDB.Driver;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Repositories;
using NotificationService.Infrastructure.Settings;

namespace NotificationService.Infrastructure.Persistence.Repositories;

public class NotificationMessageRepository : INotificationMessageRepository
{
    private readonly IMongoCollection<NotificationMessage> _collection;

    public NotificationMessageRepository(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _collection = database.GetCollection<NotificationMessage>("notifications");

        // Create indexes
        var indexKeys = Builders<NotificationMessage>.IndexKeys
            .Ascending(x => x.Status)
            .Ascending(x => x.CreatedAt);
        _collection.Indexes.CreateOne(new CreateIndexModel<NotificationMessage>(indexKeys));
    }

    public async Task<NotificationMessage?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _collection.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<NotificationMessage>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _collection.Find(_ => true).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<NotificationMessage>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _collection.Find(x => x.Recipient.UserId == userId).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<NotificationMessage>> GetByStatusAsync(NotificationStatus status, CancellationToken cancellationToken = default)
    {
        return await _collection.Find(x => x.Status == status).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<NotificationMessage>> GetFailedMessagesForRetryAsync(CancellationToken cancellationToken = default)
    {
        var filter = Builders<NotificationMessage>.Filter.And(
            Builders<NotificationMessage>.Filter.Eq(x => x.Status, NotificationStatus.Failed),
            Builders<NotificationMessage>.Filter.Lt(x => x.RetryCount, 3)
        );
        return await _collection.Find(filter).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<NotificationMessage>> GetScheduledMessagesAsync(CancellationToken cancellationToken = default)
    {
        var filter = Builders<NotificationMessage>.Filter.And(
            Builders<NotificationMessage>.Filter.Eq(x => x.Status, NotificationStatus.Created),
            Builders<NotificationMessage>.Filter.Lte(x => x.ScheduledAt, DateTime.UtcNow),
            Builders<NotificationMessage>.Filter.Ne(x => x.ScheduledAt, null)
        );
        return await _collection.Find(filter).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(NotificationMessage message, CancellationToken cancellationToken = default)
    {
        await _collection.InsertOneAsync(message, cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(NotificationMessage message, CancellationToken cancellationToken = default)
    {
        await _collection.ReplaceOneAsync(x => x.Id == message.Id, message, cancellationToken: cancellationToken);
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        await _collection.DeleteOneAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<(IEnumerable<NotificationMessage> Items, long TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        NotificationStatus? status = null,
        NotificationChannel? channel = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        var filterBuilder = Builders<NotificationMessage>.Filter;
        var filters = new List<FilterDefinition<NotificationMessage>>();

        if (status.HasValue)
            filters.Add(filterBuilder.Eq(x => x.Status, status.Value));

        if (channel.HasValue)
            filters.Add(filterBuilder.Eq(x => x.Channel, channel.Value));

        if (fromDate.HasValue)
            filters.Add(filterBuilder.Gte(x => x.CreatedAt, fromDate.Value));

        if (toDate.HasValue)
            filters.Add(filterBuilder.Lte(x => x.CreatedAt, toDate.Value));

        var filter = filters.Any() ? filterBuilder.And(filters) : filterBuilder.Empty;

        var totalCount = await _collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var items = await _collection.Find(filter)
            .SortByDescending(x => x.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}

using NotificationService.Domain.Entities;

namespace NotificationService.Domain.Repositories;

public interface INotificationMessageRepository
{
    Task<NotificationMessage?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<IEnumerable<NotificationMessage>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<NotificationMessage>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<NotificationMessage>> GetByStatusAsync(Enums.NotificationStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<NotificationMessage>> GetFailedMessagesForRetryAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<NotificationMessage>> GetScheduledMessagesAsync(CancellationToken cancellationToken = default);
    Task AddAsync(NotificationMessage message, CancellationToken cancellationToken = default);
    Task UpdateAsync(NotificationMessage message, CancellationToken cancellationToken = default);
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
    Task<(IEnumerable<NotificationMessage> Items, long TotalCount)> GetPagedAsync(
        int pageNumber, 
        int pageSize, 
        Enums.NotificationStatus? status = null,
        Enums.NotificationChannel? channel = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken cancellationToken = default);
}

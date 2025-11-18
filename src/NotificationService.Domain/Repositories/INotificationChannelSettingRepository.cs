using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;

namespace NotificationService.Domain.Repositories;

public interface INotificationChannelSettingRepository
{
    Task<NotificationChannelSetting?> GetByChannelAsync(NotificationChannel channel, CancellationToken cancellationToken = default);
    Task<IEnumerable<NotificationChannelSetting>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<NotificationChannelSetting>> GetEnabledChannelsAsync(CancellationToken cancellationToken = default);
    Task AddAsync(NotificationChannelSetting setting, CancellationToken cancellationToken = default);
    Task UpdateAsync(NotificationChannelSetting setting, CancellationToken cancellationToken = default);
    Task DeleteAsync(NotificationChannel channel, CancellationToken cancellationToken = default);
}

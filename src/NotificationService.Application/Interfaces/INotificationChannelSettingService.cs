using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;

namespace NotificationService.Application.Interfaces;

public interface INotificationChannelSettingService
{
    Task<NotificationChannelSetting?> GetChannelSettingAsync(NotificationChannel channel, CancellationToken cancellationToken = default);
    Task<IEnumerable<NotificationChannelSetting>> GetAllChannelSettingsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<NotificationChannelSetting>> GetEnabledChannelsAsync(CancellationToken cancellationToken = default);
    Task UpdateChannelSettingAsync(NotificationChannelSetting setting, CancellationToken cancellationToken = default);
}

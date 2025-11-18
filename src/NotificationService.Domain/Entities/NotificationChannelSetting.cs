using NotificationService.Domain.Common;
using NotificationService.Domain.Enums;

namespace NotificationService.Domain.Entities;

public class NotificationChannelSetting : Entity
{
    public NotificationChannel Channel { get; private set; }
    public bool IsEnabled { get; private set; }
    public Dictionary<string, string> Configuration { get; private set; }
    public int Priority { get; private set; }

    private NotificationChannelSetting()
    {
        Configuration = new Dictionary<string, string>();
    }

    public NotificationChannelSetting(
        NotificationChannel channel, 
        bool isEnabled, 
        Dictionary<string, string> configuration,
        int priority = 0)
    {
        Channel = channel;
        IsEnabled = isEnabled;
        Configuration = configuration ?? new Dictionary<string, string>();
        Priority = priority;
    }

    public void Enable()
    {
        IsEnabled = true;
        SetUpdatedAt();
    }

    public void Disable()
    {
        IsEnabled = false;
        SetUpdatedAt();
    }

    public void UpdateConfiguration(Dictionary<string, string> configuration)
    {
        Configuration = configuration ?? new Dictionary<string, string>();
        SetUpdatedAt();
    }

    public void UpdatePriority(int priority)
    {
        Priority = priority;
        SetUpdatedAt();
    }
}

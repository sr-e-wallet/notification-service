using Microsoft.AspNetCore.SignalR;
using NotificationService.API.Hubs;

namespace NotificationService.API.Services;

public class SignalRNotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly ILogger<SignalRNotificationService> _logger;

    public SignalRNotificationService(
        IHubContext<NotificationHub> hubContext,
        ILogger<SignalRNotificationService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task SendNotificationToUserAsync(string userId, object notification)
    {
        try
        {
            await _hubContext.Clients.Group(userId).SendAsync("ReceiveNotification", notification);
            _logger.LogInformation("SignalR notification sent to user {UserId}", userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send SignalR notification to user {UserId}", userId);
        }
    }

    public async Task BroadcastNotificationAsync(object notification)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", notification);
            _logger.LogInformation("SignalR notification broadcasted to all users");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to broadcast SignalR notification");
        }
    }
}

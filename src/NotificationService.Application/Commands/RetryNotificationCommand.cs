using MediatR;

namespace NotificationService.Application.Commands;

public class RetryNotificationCommand : IRequest<bool>
{
    public string NotificationId { get; set; } = string.Empty;
}

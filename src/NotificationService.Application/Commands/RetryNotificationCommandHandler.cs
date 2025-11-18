using MediatR;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Interfaces;
using NotificationService.Domain.Repositories;

namespace NotificationService.Application.Commands;

public class RetryNotificationCommandHandler : IRequestHandler<RetryNotificationCommand, bool>
{
    private readonly INotificationMessageRepository _messageRepository;
    private readonly INotificationSender _notificationSender;
    private readonly ILogger<RetryNotificationCommandHandler> _logger;

    public RetryNotificationCommandHandler(
        INotificationMessageRepository messageRepository,
        INotificationSender notificationSender,
        ILogger<RetryNotificationCommandHandler> logger)
    {
        _messageRepository = messageRepository;
        _notificationSender = notificationSender;
        _logger = logger;
    }

    public async Task<bool> Handle(RetryNotificationCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Retrying notification {NotificationId}", request.NotificationId);

        var message = await _messageRepository.GetByIdAsync(request.NotificationId, cancellationToken);
        if (message == null)
        {
            _logger.LogWarning("Notification {NotificationId} not found", request.NotificationId);
            return false;
        }

        if (!message.CanRetry())
        {
            _logger.LogWarning("Notification {NotificationId} cannot be retried", request.NotificationId);
            return false;
        }

        message.MarkForRetry();
        message.MarkAsPending();
        await _messageRepository.UpdateAsync(message, cancellationToken);

        // Send notification asynchronously
        _ = Task.Run(async () =>
        {
            try
            {
                await _notificationSender.SendAsync(message, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retry notification {NotificationId}", message.Id);
            }
        }, cancellationToken);

        _logger.LogInformation("Notification {NotificationId} marked for retry", request.NotificationId);
        return true;
    }
}

using MediatR;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Interfaces;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Repositories;
using NotificationService.Domain.ValueObjects;

namespace NotificationService.Application.Commands;

public class SendNotificationCommandHandler : IRequestHandler<SendNotificationCommand, string>
{
    private readonly INotificationMessageRepository _messageRepository;
    private readonly INotificationSender _notificationSender;
    private readonly ILogger<SendNotificationCommandHandler> _logger;

    public SendNotificationCommandHandler(
        INotificationMessageRepository messageRepository,
        INotificationSender notificationSender,
        ILogger<SendNotificationCommandHandler> logger)
    {
        _messageRepository = messageRepository;
        _notificationSender = notificationSender;
        _logger = logger;
    }

    public async Task<string> Handle(SendNotificationCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processing SendNotificationCommand for user {UserId}", request.UserId);

        var recipient = new Recipient(
            request.UserId,
            request.Email,
            request.PhoneNumber,
            request.DeviceToken);

        var content = new NotificationContent(
            request.Title,
            request.Body,
            request.Data);

        var message = new NotificationMessage(
            request.Type,
            request.Channel,
            recipient,
            content,
            request.ScheduledAt,
            metadata: request.Metadata);

        await _messageRepository.AddAsync(message, cancellationToken);

        // If not scheduled, send immediately
        if (!message.IsScheduled())
        {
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
                    _logger.LogError(ex, "Failed to send notification {NotificationId}", message.Id);
                }
            }, cancellationToken);
        }

        _logger.LogInformation("Notification {NotificationId} created successfully", message.Id);
        return message.Id;
    }
}

using MediatR;
using NotificationService.Application.DTOs;
using NotificationService.Domain.Repositories;

namespace NotificationService.Application.Queries;

public class GetNotificationByIdQueryHandler : IRequestHandler<GetNotificationByIdQuery, NotificationMessageDto?>
{
    private readonly INotificationMessageRepository _repository;

    public GetNotificationByIdQueryHandler(INotificationMessageRepository repository)
    {
        _repository = repository;
    }

    public async Task<NotificationMessageDto?> Handle(GetNotificationByIdQuery request, CancellationToken cancellationToken)
    {
        var message = await _repository.GetByIdAsync(request.NotificationId, cancellationToken);
        if (message == null)
            return null;

        return new NotificationMessageDto
        {
            Id = message.Id,
            Type = message.Type,
            Channel = message.Channel,
            UserId = message.Recipient.UserId,
            Email = message.Recipient.Email,
            PhoneNumber = message.Recipient.PhoneNumber,
            DeviceToken = message.Recipient.DeviceToken,
            Title = message.Content.Title,
            Body = message.Content.Body,
            Data = message.Content.Data,
            Status = message.Status,
            RetryCount = message.RetryCount,
            MaxRetryCount = message.MaxRetryCount,
            ScheduledAt = message.ScheduledAt,
            SentAt = message.SentAt,
            ErrorMessage = message.ErrorMessage,
            Metadata = message.Metadata,
            CreatedAt = message.CreatedAt,
            UpdatedAt = message.UpdatedAt,
            StatusLogs = message.StatusLogs.Select(log => new NotificationStatusLogDto
            {
                Status = log.Status,
                Message = log.Message,
                Timestamp = log.Timestamp
            }).ToList()
        };
    }
}

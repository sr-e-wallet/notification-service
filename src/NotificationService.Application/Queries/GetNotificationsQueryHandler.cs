using MediatR;
using NotificationService.Application.DTOs;
using NotificationService.Domain.Repositories;

namespace NotificationService.Application.Queries;

public class GetNotificationsQueryHandler : IRequestHandler<GetNotificationsQuery, PagedResultDto<NotificationMessageDto>>
{
    private readonly INotificationMessageRepository _repository;

    public GetNotificationsQueryHandler(INotificationMessageRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResultDto<NotificationMessageDto>> Handle(GetNotificationsQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _repository.GetPagedAsync(
            request.PageNumber,
            request.PageSize,
            request.Status,
            request.Channel,
            request.FromDate,
            request.ToDate,
            cancellationToken);

        var dtos = items.Select(message => new NotificationMessageDto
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
        });

        return new PagedResultDto<NotificationMessageDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}

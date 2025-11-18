using MediatR;
using NotificationService.Application.DTOs;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Repositories;

namespace NotificationService.Application.Queries;

public class GetNotificationStatisticsQueryHandler : IRequestHandler<GetNotificationStatisticsQuery, NotificationStatisticsDto>
{
    private readonly INotificationMessageRepository _repository;

    public GetNotificationStatisticsQueryHandler(INotificationMessageRepository repository)
    {
        _repository = repository;
    }

    public async Task<NotificationStatisticsDto> Handle(GetNotificationStatisticsQuery request, CancellationToken cancellationToken)
    {
        var allMessages = await _repository.GetAllAsync(cancellationToken);

        if (request.FromDate.HasValue)
            allMessages = allMessages.Where(m => m.CreatedAt >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            allMessages = allMessages.Where(m => m.CreatedAt <= request.ToDate.Value);

        var messagesList = allMessages.ToList();

        return new NotificationStatisticsDto
        {
            TotalNotifications = messagesList.Count,
            SentNotifications = messagesList.Count(m => m.Status == NotificationStatus.Sent),
            FailedNotifications = messagesList.Count(m => m.Status == NotificationStatus.Failed),
            PendingNotifications = messagesList.Count(m => m.Status == NotificationStatus.Pending),
            NotificationsByChannel = messagesList
                .GroupBy(m => m.Channel)
                .ToDictionary(g => g.Key, g => (long)g.Count()),
            NotificationsByStatus = messagesList
                .GroupBy(m => m.Status)
                .ToDictionary(g => g.Key, g => (long)g.Count()),
            NotificationsByDate = messagesList
                .GroupBy(m => m.CreatedAt.Date.ToString("yyyy-MM-dd"))
                .ToDictionary(g => g.Key, g => (long)g.Count())
        };
    }
}

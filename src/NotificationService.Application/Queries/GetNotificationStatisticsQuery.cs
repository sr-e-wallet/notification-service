using MediatR;
using NotificationService.Application.DTOs;

namespace NotificationService.Application.Queries;

public class GetNotificationStatisticsQuery : IRequest<NotificationStatisticsDto>
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

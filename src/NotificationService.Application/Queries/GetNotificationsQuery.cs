using MediatR;
using NotificationService.Application.DTOs;
using NotificationService.Domain.Enums;

namespace NotificationService.Application.Queries;

public class GetNotificationsQuery : IRequest<PagedResultDto<NotificationMessageDto>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public NotificationStatus? Status { get; set; }
    public NotificationChannel? Channel { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

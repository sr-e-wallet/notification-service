using MediatR;
using NotificationService.Application.DTOs;
using NotificationService.Domain.Enums;

namespace NotificationService.Application.Queries;

public class GetNotificationByIdQuery : IRequest<NotificationMessageDto?>
{
    public string NotificationId { get; set; } = string.Empty;
}

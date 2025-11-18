using MediatR;
using Microsoft.AspNetCore.Mvc;
using NotificationService.Application.Commands;
using NotificationService.Application.Queries;
using NotificationService.Domain.Enums;

namespace NotificationService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<NotificationsController> _logger;

    public NotificationsController(IMediator mediator, ILogger<NotificationsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Send a new notification
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> SendNotification([FromBody] SendNotificationCommand command)
    {
        var notificationId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetNotification), new { id = notificationId }, new { id = notificationId });
    }

    /// <summary>
    /// Get notification by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetNotification(string id)
    {
        var notification = await _mediator.Send(new GetNotificationByIdQuery { NotificationId = id });
        if (notification == null)
            return NotFound();

        return Ok(notification);
    }

    /// <summary>
    /// Get paginated list of notifications
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetNotifications(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] NotificationStatus? status = null,
        [FromQuery] NotificationChannel? channel = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        var query = new GetNotificationsQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            Status = status,
            Channel = channel,
            FromDate = fromDate,
            ToDate = toDate
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Retry a failed notification
    /// </summary>
    [HttpPost("{id}/retry")]
    public async Task<IActionResult> RetryNotification(string id)
    {
        var success = await _mediator.Send(new RetryNotificationCommand { NotificationId = id });
        if (!success)
            return BadRequest(new { message = "Cannot retry this notification" });

        return Ok(new { message = "Notification queued for retry" });
    }

    /// <summary>
    /// Get notification statistics
    /// </summary>
    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics(
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        var query = new GetNotificationStatisticsQuery
        {
            FromDate = fromDate,
            ToDate = toDate
        };

        var statistics = await _mediator.Send(query);
        return Ok(statistics);
    }
}

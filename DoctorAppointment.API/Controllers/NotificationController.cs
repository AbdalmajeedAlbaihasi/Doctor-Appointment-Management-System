using System.Security.Claims;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTOs;
using DoctorAppointment.Application.Features.Notifications.Commands;
using DoctorAppointment.Application.Features.Notifications.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointment.API.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetNotifications(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userId, out var currentUserId))
            return Unauthorized(ApiResponse<object>.Fail("Unauthorized access."));

        var result = await mediator.Send(
            new GetNotificationsQuery(currentUserId),
            cancellationToken);

        return Ok(ApiResponse<IEnumerable<NotificationDto>>.Ok(result ?? [], "Notifications retrieved successfully."));
    }

    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkAsRead(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userId, out var currentUser))
            return Unauthorized(ApiResponse<object>.Fail("Unauthorized access."));

        var result = await mediator.Send(
            new MarkNotificationAsReadCommand(currentUser, id),
            cancellationToken);

        return Ok(ApiResponse<bool>.Ok(result, "Notification marked as read."));
    }
}

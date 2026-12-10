
using DoctorAppointment.Application.Commands.Schedules;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO.Schedules;
using DoctorAppointment.Application.Handlers.Commands.Schedules;
using DoctorAppointment.Application.Handlers.Queries.Schedules;
using DoctorAppointment.Application.Queries.Schedules;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DoctorAppointment.API.Controllers
{
    [ApiController]
    [Route("api")]
    public class DoctorScheduleController : ControllerBase
    {
        private readonly CreateScheduleCommandHandler _createHandler;
        private readonly DeleteScheduleCommandHandler _deleteHandler;
        private readonly GetDoctorSchedulesQueryHandler _getHandler;

        public DoctorScheduleController(CreateScheduleCommandHandler createHandler, DeleteScheduleCommandHandler deleteHandler, GetDoctorSchedulesQueryHandler getHandler)
        {
            _createHandler = createHandler;
            _deleteHandler = deleteHandler;
            _getHandler = getHandler;
        }

        [HttpPost("doctor/schedules")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Create([FromBody] CreateScheduleDto dto, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return ErrorResponse(ErrorType.Unauthorized, "User identity claim is missing.");

            var result = await _createHandler.Handle(new CreateScheduleCommand(userId, dto.StartTime.UtcDateTime, dto.EndTime.UtcDateTime), cancellationToken);
            if (!result.IsSuccess) return ErrorResponse(result.ErrorType, result.Error);

            return StatusCode(201, ApiResponse<object>.Ok(new { id = result.Value }, "Schedule created successfully."));
        }

        [HttpGet("doctors/{doctorId:int}/schedules")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAvailable(int doctorId, [FromQuery] DateOnly? date, CancellationToken cancellationToken)
        {
            var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow); 
            var result = await _getHandler.Handle(new GetDoctorSchedulesQuery(doctorId, targetDate), cancellationToken);
            if (!result.IsSuccess) return ErrorResponse(result.ErrorType, result.Error);
            return Ok(ApiResponse<List<ScheduleDto>>.Ok(result.Value!, "Schedules retrieved successfully."));
        }
        [HttpDelete("doctor/schedules/{id:int}")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {

            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(adminId))
                return ErrorResponse(ErrorType.Unauthorized, "User identity claim is missing.");

            var result = await _deleteHandler.Handle(new DeleteScheduleCommand(id, adminId), cancellationToken);
            if (!result.IsSuccess) return ErrorResponse(result.ErrorType, result.Error);

            return Ok(ApiResponse<object?>.Ok(null, "Schedule deleted successfully."));
        }


        private IActionResult ErrorResponse(ErrorType? type, string? message) => type switch
        {
            ErrorType.Validation => BadRequest(ApiResponse<object>.Fail(message ?? "Validation error.")),
            ErrorType.NotFound => NotFound(ApiResponse<object>.Fail(message ?? "Resource not found.")),
            ErrorType.Conflict => Conflict(ApiResponse<object>.Fail(message ?? "Conflict detected.")),
            ErrorType.Unauthorized => Unauthorized(ApiResponse<object>.Fail(message ?? "Unauthorized access.")),
            _ => StatusCode(500, ApiResponse<object>.Fail("Unexpected internal error."))
        };

    }
}

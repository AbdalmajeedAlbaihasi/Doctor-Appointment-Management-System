
using DoctorAppointment.Application.Commands.Doctors;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO.Doctors;
using DoctorAppointment.Application.Handlers.Commands.Doctors;
using DoctorAppointment.Application.Handlers.Queries.Doctors;
using DoctorAppointment.Application.Queries.Doctors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DoctorAppointment.API.Controllers
{
    [ApiController]
    [Route("api/doctor")]
    public class DoctorProfileController : ControllerBase
    {
        private readonly GetDoctorProfileQueryHandler _getHandler;
        private readonly UpdateDoctorProfileCommandHandler _updateHandler;

        public DoctorProfileController(GetDoctorProfileQueryHandler getHandler, UpdateDoctorProfileCommandHandler updateHandler)
        {
            _getHandler = getHandler;
            _updateHandler = updateHandler;
        }

        [HttpGet("/api/doctors/{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _getHandler.Handle(new GetDoctorProfileQuery(id));
            if (!result.IsSuccess) return ErrorResponse(result.ErrorType, result.Error);
            return Ok(ApiResponse<DoctorProfileDto>.Ok(result.Value!, "Doctor profile retrieved successfully."));
        }

        [HttpPut("profile")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Update([FromBody] UpdateDoctorProfileDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return ErrorResponse(ErrorType.Unauthorized, "User identity claim is missing.");

            var command = new UpdateDoctorProfileCommand(userId, dto.ClinicAdd, dto.Latitude, dto.Longitude, dto.Price, dto.Bio);
            var result = await _updateHandler.Handle(command);
            if (!result.IsSuccess) return ErrorResponse(result.ErrorType, result.Error);
            return Ok(ApiResponse<object?>.Ok(null, "Doctor profile updated successfully."));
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

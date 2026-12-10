
using DoctorAppointment.Application.Commands.Doctors;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO.Doctors;
using DoctorAppointment.Application.Handlers.Commands.Doctors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DoctorAppointment.API.Controllers
{
    [ApiController]
    [Route("api/admin/doctors")]
    [Authorize(Roles = "Admin")]
    public class AdminDoctorsController : ControllerBase
    {
        private readonly CreateDoctorCommandHandler _createHandler;

        public AdminDoctorsController(CreateDoctorCommandHandler createHandler)
        {
            _createHandler = createHandler;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDoctorDto dto, CancellationToken cancellationToken)
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(adminId))
                return ErrorResponse(ErrorType.Unauthorized, "User identity claim is missing.");

            var command = new CreateDoctorCommand(dto.FullName, dto.Email, dto.PhoneNumber, dto.SpecialtyId, dto.LicenseNumber, dto.ClinicAdd, dto.Latitude, dto.Longitude, dto.Price, dto.Bio, adminId);
            var result = await _createHandler.Handle(command, cancellationToken);
            if (!result.IsSuccess) return ErrorResponse(result.ErrorType, result.Error);

            return Created($"/api/doctors/{result.Value!.DoctorId}", ApiResponse<CreateDoctorResponseDto>.Ok(result.Value!, "Doctor created successfully."));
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

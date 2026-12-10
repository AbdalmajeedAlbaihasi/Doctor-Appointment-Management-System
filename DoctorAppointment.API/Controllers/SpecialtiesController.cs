
using DoctorAppointment.Application.Commands.Specialties;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO.Specialties;
using DoctorAppointment.Application.Handlers.Commands.Specialties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DoctorAppointment.API.Controllers
{
    [ApiController]
    [Route("api/admin/specialties")]
    [Authorize(Roles = "Admin")]
    public class SpecialtiesController : ControllerBase
    {
        private readonly CreateSpecialtyCommandHandler _createHandler;
        private readonly UpdateSpecialtyCommandHandler _updateHandler;

        public SpecialtiesController(CreateSpecialtyCommandHandler createHandler, UpdateSpecialtyCommandHandler updateHandler)
        {
            _createHandler = createHandler;
            _updateHandler = updateHandler;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SpecialtyRequestDto request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _createHandler.Handle(new CreateSpecialtyCommand(request.Name, userId));

            if (!result.IsSuccess)
                return ErrorResponse(result.ErrorType, result.Error);

            return StatusCode(201, ApiResponse<object>.Ok(new { id = result.Value }, "Specialty created successfully."));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SpecialtyRequestDto request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _updateHandler.Handle(new UpdateSpecialtyCommand(id, request.Name, userId));

            if (!result.IsSuccess)
                return ErrorResponse(result.ErrorType, result.Error);

            return Ok(ApiResponse<object?>.Ok(null, "Specialty updated successfully."));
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

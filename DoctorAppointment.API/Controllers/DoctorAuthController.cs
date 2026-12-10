
using DoctorAppointment.Application.Commands.Doctors;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO.Doctors;
using DoctorAppointment.Application.Handlers.Commands.Doctors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointment.API.Controllers
{
    [ApiController]
    [Route("api/doctor")]
    public class DoctorAuthController : ControllerBase
    {
        private readonly DoctorLoginCommandHandler _loginHandler;
        private readonly ChangeDoctorPasswordCommandHandler _changePasswordHandler;

        public DoctorAuthController(DoctorLoginCommandHandler loginHandler, ChangeDoctorPasswordCommandHandler changePasswordHandler)
        {
            _loginHandler = loginHandler;
            _changePasswordHandler = changePasswordHandler;
        }

        [HttpPost("auth/login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] DoctorLoginDto dto)
        {
            var result = await _loginHandler.Handle(new DoctorLoginCommand(dto.EmailOrPhone, dto.Password));
            if (!result.IsSuccess) return ErrorResponse(result.ErrorType, result.Error);
            return Ok(ApiResponse<DoctorLoginResponseDto>.Ok(result.Value!, "Login successful."));
        }

        [HttpPost("change-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ChangePassword([FromBody] ChangeDoctorPasswordDto dto)
        {
            var result = await _changePasswordHandler.Handle(new ChangeDoctorPasswordCommand(dto.Email, dto.PasswordChangeToken, dto.NewPassword));
            if (!result.IsSuccess) return ErrorResponse(result.ErrorType, result.Error);

            return Ok(ApiResponse<object>.Ok(new { accessToken = result.Value }, "Password changed successfully."));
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

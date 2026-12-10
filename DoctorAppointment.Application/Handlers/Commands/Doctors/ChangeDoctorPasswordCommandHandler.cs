
using DoctorAppointment.Application.Commands.Doctors;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Domain.Entities;
using DoctorAppointment.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace DoctorAppointment.Application.Handlers.Commands.Doctors
{
    public class ChangeDoctorPasswordCommandHandler
    {
        private readonly UserManager<User> _userManager;
        private readonly IJwtTokenService _jwtTokenService;

        public ChangeDoctorPasswordCommandHandler(UserManager<User> userManager, IJwtTokenService jwtTokenService)
        {
            _userManager = userManager;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<Result<string>> Handle(ChangeDoctorPasswordCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.Email) || string.IsNullOrWhiteSpace(command.PasswordChangeToken) || string.IsNullOrWhiteSpace(command.NewPassword))
                return Result<string>.Fail(ErrorType.Validation, "Email, change token and new password are required.");

            var user = await _userManager.FindByEmailAsync(command.Email.Trim());

            if (user is null || user.Role != UserRole.Doctor || !user.MustChangePassword)
                return Result<string>.Fail(ErrorType.Validation, "Invalid password-change request.");

            var changeResult = await _userManager.ResetPasswordAsync(user, command.PasswordChangeToken, command.NewPassword);

            if (!changeResult.Succeeded)
                return Result<string>.Fail(ErrorType.Validation, string.Join("; ", changeResult.Errors.Select(e => e.Description)));

            user.MustChangePassword = false;

            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
                return Result<string>.Fail(ErrorType.Conflict, "Password changed but account update failed. Contact support.");

            var token = _jwtTokenService.GenerateToken(user);

            return Result<string>.Ok(token);
        }
    }
}

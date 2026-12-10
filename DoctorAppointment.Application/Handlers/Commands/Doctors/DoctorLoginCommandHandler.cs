
using DoctorAppointment.Application.Commands.Doctors;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO.Doctors;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Domain.Entities;
using DoctorAppointment.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace DoctorAppointment.Application.Handlers.Commands.Doctors
{
    public class DoctorLoginCommandHandler
    {
        private readonly UserManager<User> _userManager;
        private readonly IDoctorRepository _repository;
        private readonly IJwtTokenService _jwtTokenService;

        public DoctorLoginCommandHandler(UserManager<User> userManager, IDoctorRepository repository, IJwtTokenService jwtTokenService)
        {
            _userManager = userManager;
            _repository = repository;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<Result<DoctorLoginResponseDto>> Handle(DoctorLoginCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.EmailOrPhone) || string.IsNullOrWhiteSpace(command.Password))
                return Result<DoctorLoginResponseDto>.Fail(ErrorType.Validation, "Email/phone and password are required.");

            var login = command.EmailOrPhone.Trim();
            var user = await _userManager.FindByEmailAsync(login) ?? await _repository.GetUserByPhoneAsync(login);

            if (user is null || user.Role != UserRole.Doctor || await _repository.GetByUserIdAsync(user.Id) is null)
                return Result<DoctorLoginResponseDto>.Fail(ErrorType.Unauthorized, "Invalid credentials.");

            if (await _userManager.IsLockedOutAsync(user))
                return Result<DoctorLoginResponseDto>.Fail(ErrorType.Unauthorized, "Invalid credentials or account locked.");

            if (!await _userManager.CheckPasswordAsync(user, command.Password))
            {
                await _userManager.AccessFailedAsync(user);
                return Result<DoctorLoginResponseDto>.Fail(ErrorType.Unauthorized, "Invalid credentials or account locked.");
            }

            await _userManager.ResetAccessFailedCountAsync(user);

            if (user.MustChangePassword)
            {
                var changeToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                return Result<DoctorLoginResponseDto>.Ok(new DoctorLoginResponseDto { RequiresPasswordChange = true, Email = user.Email, PasswordChangeToken = changeToken });
            }

            return Result<DoctorLoginResponseDto>.Ok(new DoctorLoginResponseDto { RequiresPasswordChange = false, AccessToken = _jwtTokenService.GenerateToken(user) });
        }
    }
}

using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Application.DTO;
using DoctorAppointment.Domain.Entities;
using DoctorAppointment.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Application.Features.Auth.Commands.LoginPatient;

public class LoginPatientHandler : IRequestHandler<LoginPatientCommand, ApiResponse<AuthResponseDto>>
{
    private readonly UserManager<User> _users;
    private readonly IJwtTokenService _jwt;

    public LoginPatientHandler(UserManager<User> users, IJwtTokenService jwt)
    {
        _users = users;
        _jwt = jwt;
    }

    public async Task<ApiResponse<AuthResponseDto>> Handle(LoginPatientCommand r, CancellationToken ct)
    {
        var user = r.EmailOrPhone.Contains('@')
            ? await _users.FindByEmailAsync(r.EmailOrPhone)
            : await _users.Users.FirstOrDefaultAsync(u => u.PhoneNumber == r.EmailOrPhone, ct);

        // same message for "not found" and "wrong password" so nobody can probe which emails exist
        if (user is null || user.Role != UserRole.Patient || !await _users.CheckPasswordAsync(user, r.Password))
            return ApiResponse<AuthResponseDto>.Fail("Invalid credentials");

        var token = _jwt.Generate(user);
        return ApiResponse<AuthResponseDto>.Ok(
            new AuthResponseDto(token, user.Id, user.FullName, user.Email!), "Logged in");
    }
}
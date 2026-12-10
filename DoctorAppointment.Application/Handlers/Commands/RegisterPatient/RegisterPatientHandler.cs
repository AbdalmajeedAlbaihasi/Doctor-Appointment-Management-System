using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO;
using DoctorAppointment.Application.Features.Auth.Commands.RegisterPatient;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Domain.Entities;
using DoctorAppointment.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Application.Handlers.Commands.RegisterPatient;

public class RegisterPatientHandler : IRequestHandler<RegisterPatientCommand, ApiResponse<AuthResponseDto>>
{
    private readonly UserManager<User> _users;
    private readonly IJwtTokenService _jwt;

    public RegisterPatientHandler(UserManager<User> users, IJwtTokenService jwt)
    {
        _users = users;
        _jwt = jwt;
    }

    public async Task<ApiResponse<AuthResponseDto>> Handle(RegisterPatientCommand r, CancellationToken ct)
    {
        if (await _users.Users.AnyAsync(u => u.PhoneNumber == r.PhoneNumber, ct))
            return ApiResponse<AuthResponseDto>.Fail("Phone number already in use");

        var user = new User
        {
            FullName = r.FullName,
            Email = r.Email,
            UserName = r.Email,
            PhoneNumber = r.PhoneNumber,
            Role = UserRole.Patient,
            Patient = new Patient()   
        };

        var result = await _users.CreateAsync(user, r.Password);   
        if (!result.Succeeded)
            return ApiResponse<AuthResponseDto>.Fail("Registration failed",
                result.Errors.Select(e => e.Description).ToList());

        var token = _jwt.Generate(user);
        return ApiResponse<AuthResponseDto>.Ok(
            new AuthResponseDto(token, user.Id, user.FullName, user.Email!), "Registered");
    }
}
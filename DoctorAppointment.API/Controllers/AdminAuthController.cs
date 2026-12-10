using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Domain.Entities;
using DoctorAppointment.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointment.API.Controllers;

[ApiController]
[Route("api/admin/auth")]
public class AdminAuthController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly IJwtTokenService _jwt;

    public AdminAuthController(UserManager<User> userManager, IJwtTokenService jwt)
    {
        _userManager = userManager;
        _jwt = jwt;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AdminLoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email.Trim());
        if (user is null || user.Role != UserRole.Admin || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return Unauthorized(ApiResponse<object>.Fail("Invalid admin credentials."));

        var token = _jwt.GenerateToken(user);
        return Ok(ApiResponse<object>.Ok(new { token, user.Id, user.FullName, user.Email }, "Admin logged in."));
    }
}

public record AdminLoginDto(string Email, string Password);

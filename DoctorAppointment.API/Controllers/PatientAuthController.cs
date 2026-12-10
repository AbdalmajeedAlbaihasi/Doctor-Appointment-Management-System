using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.Features.Auth;
using DoctorAppointment.Application.Features.Auth.Commands.LoginPatient;
using DoctorAppointment.Application.Features.Auth.Commands.RegisterPatient;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointment.API.Controllers;

[ApiController]
[Route("api/patient/auth")]
public class PatientAuthController : ControllerBase
{
    private readonly ISender _sender;
    public PatientAuthController(ISender sender) => _sender = sender;

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterPatientCommand command)
    {
        var res = await _sender.Send(command);
        return res.Success ? Ok(res) : BadRequest(res);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginPatientCommand command)
    {
        var res = await _sender.Send(command);
        return res.Success ? Ok(res) : Unauthorized(res);
    }
}
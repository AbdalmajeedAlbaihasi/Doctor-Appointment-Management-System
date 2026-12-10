using System.Security.Claims;
using DoctorAppointment.Application.Commands.UpdatePatientProfile;
using DoctorAppointment.Application.Queries.GetPatientProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointment.API.Controllers;

[ApiController]
[Route("api/patient/profile")]
[Authorize(Roles = "Patient")]
public class PatientProfileController : ControllerBase
{
    private readonly ISender _sender;
    public PatientProfileController(ISender sender) => _sender = sender;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var res = await _sender.Send(new GetPatientProfileQuery(UserId));
        return res.Success ? Ok(res) : NotFound(res);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdatePatientProfileRequest req)
    {
        var res = await _sender.Send(new UpdatePatientProfileCommand(
            UserId, req.FullName, req.ProfilePhoto, req.Latitude, req.Longitude));
        return res.Success ? Ok(res) : NotFound(res);
    }
}

public record UpdatePatientProfileRequest(
    string FullName, string? ProfilePhoto, double Latitude, double Longitude);

using DoctorAppointment.Application.Commands.UpdatePatientProfile;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Application.Handlers.Commands.UpdatePatientProfile;

public class UpdatePatientProfileHandler : IRequestHandler<UpdatePatientProfileCommand, ApiResponse>
{
    private readonly IAppDbContext _db;

    public UpdatePatientProfileHandler(IAppDbContext db) => _db = db;

    public async Task<ApiResponse> Handle(UpdatePatientProfileCommand r, CancellationToken ct)
    {
        var patient = await _db.Patients
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == r.UserId, ct);

        if (patient is null)
            return ApiResponse.Fail("Patient profile not found.");

        patient.User.FullName = r.FullName.Trim();
        if (!string.IsNullOrWhiteSpace(r.ProfilePhoto))
            patient.ProfilePhoto = r.ProfilePhoto.Trim();

        patient.Latitude = r.Latitude;
        patient.Longitude = r.Longitude;
        patient.UpdatedAt = DateTime.UtcNow;
        patient.UpdatedBy = r.UserId.ToString();

        await _db.SaveChangesAsync(ct);
        return ApiResponse.Ok("Profile updated successfully.");
    }
}

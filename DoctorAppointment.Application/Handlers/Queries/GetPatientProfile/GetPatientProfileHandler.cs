using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Application.Queries.GetPatientProfile;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Application.Handlers.Queries.GetPatientProfile;

public class GetPatientProfileHandler : IRequestHandler<GetPatientProfileQuery, ApiResponse<PatientProfileDto>>
{
    private readonly IAppDbContext _db;
    public GetPatientProfileHandler(IAppDbContext db) => _db = db;

    public async Task<ApiResponse<PatientProfileDto>> Handle(GetPatientProfileQuery q, CancellationToken ct)
    {
        var dto = await _db.Patients
            .AsNoTracking()
            .Where(p => p.UserId == q.UserId)
            .Select(p => new PatientProfileDto(
                p.User.FullName,
                p.User.Email!,
                p.User.PhoneNumber,
                p.BirthDate,
                p.ProfilePhoto,
                p.Latitude,
                p.Longitude))
            .FirstOrDefaultAsync(ct);

        return dto is null
            ? ApiResponse<PatientProfileDto>.Fail("Patient not found")
            : ApiResponse<PatientProfileDto>.Ok(dto);
    }
}
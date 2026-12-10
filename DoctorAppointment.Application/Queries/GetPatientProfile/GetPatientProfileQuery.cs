using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO;
using MediatR;

namespace DoctorAppointment.Application.Queries.GetPatientProfile;

public record GetPatientProfileQuery(int UserId) : IRequest<ApiResponse<PatientProfileDto>>;
using DoctorAppointment.Application.Common;
using MediatR;

namespace DoctorAppointment.Application.Commands.UpdatePatientProfile;

public record UpdatePatientProfileCommand(
    int UserId,
    string FullName,
    string? ProfilePhoto,
    double Latitude,
    double Longitude) : IRequest<ApiResponse>;
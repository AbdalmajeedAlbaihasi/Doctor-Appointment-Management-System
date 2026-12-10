using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO;
using MediatR;

namespace DoctorAppointment.Application.Features.Auth.Commands.RegisterPatient;

public record RegisterPatientCommand(string FullName, string Email, string PhoneNumber, string Password)
    : IRequest<ApiResponse<AuthResponseDto>>;
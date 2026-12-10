using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO;
using MediatR;

namespace DoctorAppointment.Application.Features.Auth.Commands.LoginPatient;

public record LoginPatientCommand(string EmailOrPhone, string Password)
    : IRequest<ApiResponse<AuthResponseDto>>;
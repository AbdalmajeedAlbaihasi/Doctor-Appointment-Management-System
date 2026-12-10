namespace DoctorAppointment.Application.DTO;

public record AuthResponseDto(string Token, int UserId, string FullName, string Email);
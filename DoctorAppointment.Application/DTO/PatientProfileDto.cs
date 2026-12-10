namespace DoctorAppointment.Application.DTO;

public record PatientProfileDto(
    string FullName,
    string Email,
    string? PhoneNumber,
    DateTime? BirthDate,
    string ProfilePhoto,
    double? Latitude,
    double? Longitude);
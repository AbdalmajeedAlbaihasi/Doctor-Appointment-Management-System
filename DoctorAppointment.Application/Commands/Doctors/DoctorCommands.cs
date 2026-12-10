
namespace DoctorAppointment.Application.Commands.Doctors
{
    public record CreateDoctorCommand(string FullName, string Email, string PhoneNumber, int SpecialtyId, string LicenseNumber, string ClinicAdd, double Latitude, double Longitude, decimal Price, string Bio, string AdminUserId);
    public record DoctorLoginCommand(string EmailOrPhone, string Password);
    public record ChangeDoctorPasswordCommand(string Email, string PasswordChangeToken, string NewPassword);
    public record UpdateDoctorProfileCommand(string UserId, string? ClinicAdd, double? Latitude, double? Longitude, decimal? Price, string? Bio);
}

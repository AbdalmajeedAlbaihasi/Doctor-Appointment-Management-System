
namespace DoctorAppointment.Application.DTO.Doctors
{
    public class DoctorLoginResponseDto
    {
        public bool RequiresPasswordChange { get; set; }
        public string? AccessToken { get; set; }
        public string? PasswordChangeToken { get; set; }
        public string? Email { get; set; }
    }
}

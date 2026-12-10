
namespace DoctorAppointment.Application.DTO.Doctors
{
    public class CreateDoctorResponseDto
    {
        public int DoctorId { get; set; }
        public string TemporaryPassword { get; set; } = string.Empty;
    }
}

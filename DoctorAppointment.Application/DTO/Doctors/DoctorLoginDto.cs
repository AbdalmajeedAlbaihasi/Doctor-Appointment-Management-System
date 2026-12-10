
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTO.Doctors
{
    public class DoctorLoginDto
    {
        [Required]
        public string EmailOrPhone { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}

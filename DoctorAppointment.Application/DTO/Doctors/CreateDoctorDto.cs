
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTO.Doctors
{
    public class CreateDoctorDto
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int SpecialtyId { get; set; }

        [Required, MaxLength(50)]
        public string LicenseNumber { get; set; } = string.Empty;

        [MaxLength(200)]
        public string ClinicAdd { get; set; } = string.Empty;

        [Range(-90, 90)]
        public double Latitude { get; set; }

        [Range(-180, 180)]
        public double Longitude { get; set; }

        [Range(typeof(decimal), "0", "99999999")]
        public decimal Price { get; set; }

        public string Bio { get; set; } = string.Empty;
    }
}

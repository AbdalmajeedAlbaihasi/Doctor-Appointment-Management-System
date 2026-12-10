
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTO.Doctors
{
    public class UpdateDoctorProfileDto
    {
        [MaxLength(200)]
        public string? ClinicAdd { get; set; }

        [Range(typeof(decimal), "0", "99999999")]
        public decimal? Price { get; set; }

        [Range(-90, 90)]
        public double? Latitude { get; set; }

        [Range(-180, 180)]
        public double? Longitude { get; set; }

        public string? Bio { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTO.Specialties
{
    public class SpecialtyRequestDto
    {
        [Required(ErrorMessage = "Specialty name is required.")]
        [MaxLength(100, ErrorMessage = "Specialty name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;
    }
}

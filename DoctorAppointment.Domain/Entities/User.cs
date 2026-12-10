
using DoctorAppointment.Domain.Enums;
using Microsoft.AspNetCore.Identity;
namespace DoctorAppointment.Domain.Entities
{
    public class User : IdentityUser<int> // it has its own id email, and pass
    {

        // full name
        public string FullName { get; set; } = string.Empty;
        
        public Patient Patient { get; set; } = null!;
        public Doctor Doctor { get; set; } = null!;
        public bool MustChangePassword { get; set; }
        // role
        public UserRole Role { get; set; } = UserRole.Patient;
    }

}
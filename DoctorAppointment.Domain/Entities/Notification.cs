using DoctorAppointment.Domain.Entities.Common;

namespace DoctorAppointment.Domain.Entities
{
    public class Notification:BaseEntity
    {
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;


        public int DoctorId { get; set; }
        public Doctor Doctor{ get;set; }= null!;
    
        public string? Title { get; set;}
        public string? Content { get; set;}
        public bool IsRead { get; set; } = false;
        
    }
}
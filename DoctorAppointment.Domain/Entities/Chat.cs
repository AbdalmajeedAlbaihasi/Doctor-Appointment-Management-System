using DoctorAppointment.Domain.Entities.Common;

namespace DoctorAppointment.Domain.Entities
{
    public class Chat : BaseEntity
    {
       
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; } = false; 

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;


        public int DoctorId { get; set; }
        public Doctor Doctor{ get;set; }= null!;

        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;


        public int SenderId { get; set; } 

    
    }
}
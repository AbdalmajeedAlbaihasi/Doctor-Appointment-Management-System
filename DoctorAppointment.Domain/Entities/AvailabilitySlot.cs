using DoctorAppointment.Domain.Entities.Common;

namespace DoctorAppointment.Domain.Entities
{
    public class AvailabilitySlot:BaseEntity
    {
        public int DoctorId{ get; set; }
        public Doctor Doctor { get; set; } = null!;

        public DateTime StartTime { get; set; }
        public DateTime EndTime {get ;set; }
        
    }
}
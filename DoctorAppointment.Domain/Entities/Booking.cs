using DoctorAppointment.Domain.Entities.Common;
using DoctorAppointment.Domain.Enums;

namespace DoctorAppointment.Domain.Entities
{
    public class Booking : BaseEntity
    {
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;


        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public DateTime BookingDate { get; set; }
        public PaymentMethod PaymentMethod {get; set; }

        
        public BookingStatus BookingStatus { get; set; } = BookingStatus.Pending;

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();


    }
}
using DoctorAppointment.Domain.Entities.Common;

namespace DoctorAppointment.Domain.Entities
{
    public class Review : BaseEntity
    {
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;


        public int DoctorId { get; set; }
        public Doctor Doctor{ get;set; }= null!;


        public int BookingId { get; set; }
        public Booking Booking { get; set; } = null!;


        public int? Rating { get; set; } 

        public string? Comment { get; set; }



        public int? ParentReviewId { get; set; }
        public Review? ParentReview { get; set; }


        public ICollection<Review> Replies { get; set; } = new List<Review>();


    }
}
using DoctorAppointment.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DoctorAppointment.Domain.Entities
{
    // i'd let it inherit from Base entity

    public class Doctor : BaseEntity
    {
        // it would have:
            // user id(str)
        public int UserId { get; set; } 
        public User User { get; set; } = null!;


        // specialtyid (int)
        public int SpecialtyId { get; set; }
        public Specialty Specialty { get; set; } = null!;


        // license numb(str)
        public string LicenseNumber { get; set; } = string.Empty;
        
        // clinic add (str)
        public string ClinicAdd { get; set; } = string.Empty;
        
        // latitude
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        
        // price
        public decimal Price { get;set; }

        // bio
        public string Bio { get; set; } = string.Empty;
      

        public string? FullName => User?.FullName??string.Empty;
        public string? Email => User?.Email??string.Empty;
        

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<AvailabilitySlot> AvailabilitySlots { get; set; } = new List<AvailabilitySlot>();
        public ICollection<Chat> Chats { get; set; } = new List<Chat>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    

    }

}
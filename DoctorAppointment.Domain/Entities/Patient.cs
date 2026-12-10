using DoctorAppointment.Domain.Entities.Common;

namespace DoctorAppointment.Domain.Entities
{
    


    // same as Doctor class - it would inherit from BaseEntity 

    public class Patient : BaseEntity
    {
        // user id
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        // birth
        public DateTime? BirthDate { get; set; }


        // photo
        public string ProfilePhoto { get; set; } = string.Empty;
        
        // latitude and longitude
        public double Latitude { get; set; }
        public double Longitude { get; set; } 

        public string? FullName => User?.FullName??string.Empty;
        public string? Email => User?.Email??string.Empty;



        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Chat> Chats { get; set; } = new List<Chat>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    
    }
}
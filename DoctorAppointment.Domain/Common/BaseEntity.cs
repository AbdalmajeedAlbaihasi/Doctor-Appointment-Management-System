namespace DoctorAppointment.Domain.Entities.Common
{
    
    // all tables can get BaseEntity auto, instead of writing id several times.    
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;

        public string CreatedBy { get; set; } = string.Empty;
        
        public bool IsDeleted { get; set; } = false;
    }
}
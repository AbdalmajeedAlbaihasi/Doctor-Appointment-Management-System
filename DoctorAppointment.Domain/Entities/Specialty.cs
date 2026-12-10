using DoctorAppointment.Domain.Entities.Common;

namespace DoctorAppointment.Domain.Entities
{
    // specialty class inherits from BaseEntity

    public class Specialty : BaseEntity
    {
        // it has name 
        public string Name { get; set; }  = string.Empty;


        // it has many doctors (one specialty <-> many doctors)
        public ICollection<Doctor> Doctors { get;set;} = new List<Doctor>();
    
    }
}
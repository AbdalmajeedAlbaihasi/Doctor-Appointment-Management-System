namespace DoctorAppointment.Domain.Entities
{
    public class Favorite 
    {
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;


        public int DoctorId { get; set; }
        public Doctor Doctor{ get;set; }= null!;
    }
}

namespace DoctorAppointment.Application.DTO.Schedules
{
    public class CreateScheduleDto
    {
        public DateTimeOffset StartTime { get; set; }
        public DateTimeOffset EndTime { get; set; }
    }
}

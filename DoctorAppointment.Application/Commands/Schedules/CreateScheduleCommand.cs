
namespace DoctorAppointment.Application.Commands.Schedules
{
    public record CreateScheduleCommand(string UserId, DateTime StartTime, DateTime EndTime);
}

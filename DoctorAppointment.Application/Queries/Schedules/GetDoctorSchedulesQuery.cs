
namespace DoctorAppointment.Application.Queries.Schedules
{
    public record GetDoctorSchedulesQuery(int DoctorId, DateOnly Date);
}

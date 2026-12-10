namespace DoctorAppointment.Application.Commands.Specialties
{
    public record UpdateSpecialtyCommand(int Id, string Name, string UserId);
}

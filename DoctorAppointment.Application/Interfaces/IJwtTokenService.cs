using DoctorAppointment.Domain.Entities;

namespace DoctorAppointment.Application.Interfaces
{
    public interface IJwtTokenService
    {
        string Generate(User user);
        string GenerateToken(User user);
    }
}


using DoctorAppointment.Domain.Entities;

namespace DoctorAppointment.Application.Interfaces
{
    public interface IDoctorRepository
    {
        Task<bool> SpecialtyExistsAsync(int specialtyId, CancellationToken cancellationToken = default);
        Task<bool> LicenseExistsAsync(string licenseNumber, CancellationToken cancellationToken = default);
        Task<bool> PhoneExistsAsync(string phoneNumber, CancellationToken cancellationToken = default);
        Task<User?> GetUserByPhoneAsync(string phoneNumber, CancellationToken cancellationToken = default);
        Task<Doctor?> GetByIdAsync(int doctorId, CancellationToken cancellationToken = default);
        Task<Doctor?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<int> AddAsync(Doctor doctor, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}

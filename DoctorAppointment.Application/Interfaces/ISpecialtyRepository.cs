
using DoctorAppointment.Domain.Entities;

namespace DoctorAppointment.Application.Interfaces
{
    public interface ISpecialtyRepository
    {
        Task<bool> NameExistsAsync(string name, int? excludeId = null);
        Task<Specialty?> GetByIdAsync(int id);
        Task<int> CreateAsync(Specialty specialty);
        Task UpdateAsync(Specialty specialty);
    }
}

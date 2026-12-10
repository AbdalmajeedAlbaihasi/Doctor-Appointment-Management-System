
using DoctorAppointment.Domain.Entities;

namespace DoctorAppointment.Application.Interfaces
{
    public interface IScheduleRepository
    {
        Task<bool> HasOverlappingSlotAsync(int doctorId, DateTime startTime, DateTime endTime, CancellationToken cancellationToken = default);
        Task<int> AddAsync(AvailabilitySlot slot, CancellationToken cancellationToken = default);
        Task<List<AvailabilitySlot>> GetAvailableAsync(int doctorId, DateTime dayStart, DateTime dayEnd, CancellationToken cancellationToken = default);
        Task<AvailabilitySlot?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> HasActiveBookingAsync(int doctorId, DateTime startTime, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}

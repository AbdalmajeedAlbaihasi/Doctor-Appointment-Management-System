
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Domain.Entities;
using DoctorAppointment.Domain.Enums;
using DoctorAppointment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Infrastructure.Repositories
{
    public class ScheduleRepository : IScheduleRepository
    {
        private readonly ApplicationDbContext _context;

        public ScheduleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<bool> HasOverlappingSlotAsync(int doctorId, DateTime startTime, DateTime endTime, CancellationToken cancellationToken = default)
        {
            return _context.AvailabilitySlots.AnyAsync(s => s.DoctorId == doctorId && !s.IsDeleted && s.StartTime < endTime && s.EndTime > startTime, cancellationToken);
        }

        public async Task<int> AddAsync(AvailabilitySlot slot, CancellationToken cancellationToken = default)
        {
            await _context.AvailabilitySlots.AddAsync(slot, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return slot.Id;
        }

        public Task<List<AvailabilitySlot>> GetAvailableAsync(int doctorId, DateTime dayStart, DateTime dayEnd, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            return _context.AvailabilitySlots.AsNoTracking()
                .Where(s => s.DoctorId == doctorId && !s.IsDeleted && s.StartTime >= dayStart && s.StartTime < dayEnd && s.StartTime > now &&
                    !_context.Bookings.Any(b => b.DoctorId == s.DoctorId && b.BookingDate == s.StartTime && !b.IsDeleted && b.BookingStatus != BookingStatus.Cancelled))
                .OrderBy(s => s.StartTime).ToListAsync(cancellationToken);
        }

        public Task<AvailabilitySlot?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return _context.AvailabilitySlots.FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, cancellationToken);
        }

        public Task<bool> HasActiveBookingAsync(int doctorId, DateTime startTime, CancellationToken cancellationToken = default)
        {
            return _context.Bookings.AnyAsync(b => b.DoctorId == doctorId && b.BookingDate == startTime && !b.IsDeleted && b.BookingStatus != BookingStatus.Cancelled, cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}

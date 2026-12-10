using DoctorAppointment.Application.Common.Interfaces;
using DoctorAppointment.Application.DTOs;
using DoctorAppointment.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Application.Features.Bookings.Queries
{
    public record GetDoctorBookingsQuery(int DoctorId, DateTime? Date) : IRequest<IEnumerable<DoctorBookingResponseDto>>;

    public class GetDoctorBookingsQueryHandler : IRequestHandler<GetDoctorBookingsQuery, IEnumerable<DoctorBookingResponseDto>>
    {
        private readonly IApplicationDbContext _context;
        public GetDoctorBookingsQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<DoctorBookingResponseDto>> Handle(GetDoctorBookingsQuery request, CancellationToken cancellationToken)
        {
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == request.DoctorId, cancellationToken);
            if (doctor == null) throw new KeyNotFoundException("Doctor not found.");

            var query = _context.Bookings.AsNoTracking()
                .Include(p => p.Patient).ThenInclude(d => d.User)
                .Where(b => b.DoctorId == doctor.Id);

            if (request.Date.HasValue)
            {
                query = query.Where(b => b.BookingDate.Date == request.Date.Value.Date);
            }

           
            var doctorBookings = await query
                .OrderByDescending(d => d.BookingDate)
                .Select(d => new DoctorBookingResponseDto(
                    d.Id,
                    d.PatientId,
                    d.Patient.FullName ?? "Patient",
                    d.BookingDate,
                    d.PaymentMethod,
                    d.BookingStatus,
                    d.Payments.FirstOrDefault() != null ? d.Payments.First().Status : PaymentStatus.Pending
                )).ToListAsync(cancellationToken);

            return doctorBookings;
        }
    }
}
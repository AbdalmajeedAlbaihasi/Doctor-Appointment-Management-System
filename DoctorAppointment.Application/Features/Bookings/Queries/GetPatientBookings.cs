using MediatR;
using DoctorAppointment.Application.DTOs;
using DoctorAppointment.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using DoctorAppointment.Domain.Enums;
namespace DoctorAppointment.Application.Features.Bookings.Queries
{
    public record GetPatientBookingsQuery(int PatientId):IRequest<IEnumerable<BookingResponseDto>>;
    public class GetPatientBookingsQueryHandler : IRequestHandler<GetPatientBookingsQuery, IEnumerable<BookingResponseDto>>
    {
        private readonly IApplicationDbContext _context;
        public GetPatientBookingsQueryHandler(IApplicationDbContext context)
            => _context=context;


        public async Task<IEnumerable<BookingResponseDto>> Handle(GetPatientBookingsQuery request, CancellationToken cancellationToken)
        {


            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == request.PatientId, cancellationToken);
            if (patient == null) throw new KeyNotFoundException("Patient not found.");

            var bookings=await _context.Bookings.AsNoTracking().Include(b=>b.Doctor).ThenInclude(d=>d.User)
            .Where(p=>p.PatientId==patient.Id).OrderByDescending(b=>b.BookingDate).Select(b=>new BookingResponseDto(
                b.Id,
                b.DoctorId,
                b.Doctor.FullName ?? "Doctor",
                b.BookingDate,
                b.PaymentMethod,
                b.BookingStatus,
                b.Payments.FirstOrDefault() != null ? b.Payments.First().Status : PaymentStatus.Pending
            )).ToListAsync(cancellationToken);
            return bookings;
        }
    }

}
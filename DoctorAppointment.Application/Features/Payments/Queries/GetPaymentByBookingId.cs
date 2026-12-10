using DoctorAppointment.Application.Common.Interfaces;
using DoctorAppointment.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Application.Features.Payments.Queries
{
    public record GetPaymentByBookingIdQuery(int BookingId, int CurrentUserId) : IRequest<PaymentResponseDto>;

    public class GetPaymentByBookingIdQueryHandler : IRequestHandler<GetPaymentByBookingIdQuery, PaymentResponseDto>
    {
        private readonly IApplicationDbContext _context;
        public GetPaymentByBookingIdQueryHandler(IApplicationDbContext context)
            => _context = context;

        public async Task<PaymentResponseDto> Handle(GetPaymentByBookingIdQuery request, CancellationToken cancellationToken)
        {
            var payment = await _context.Payments
                .Include(p => p.Booking).ThenInclude(b => b.Patient)
                .Include(p => p.Booking).ThenInclude(b => b.Doctor)
                .FirstOrDefaultAsync(p => p.BookingId == request.BookingId, cancellationToken);

            if (payment == null)
                throw new KeyNotFoundException($"Payment not found for Booking {request.BookingId}#");

            if (payment.Booking.Patient.UserId != request.CurrentUserId && payment.Booking.Doctor.UserId != request.CurrentUserId)
                throw new UnauthorizedAccessException("You are not authorized to view this payment.");

            return new PaymentResponseDto(
                payment.BookingId,
                payment.Booking.BookingStatus,
                payment.Amount,
                payment.Status,
                payment.Method
            );
        }
    }
}

using DoctorAppointment.Application.Common.Interfaces;
using DoctorAppointment.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Application.Features.Payments.Command
{
    public record RefundPaymentCommand(int PaymentId, int CurrentUserId) : IRequest<bool>;

    public class RefundPaymentCommandHandler : IRequestHandler<RefundPaymentCommand, bool>
    {
        private readonly IApplicationDbContext _context;
        public RefundPaymentCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(RefundPaymentCommand request, CancellationToken cancellationToken)
        {
            var payment = await _context.Payments
                .Include(p => p.Booking).ThenInclude(b => b.Patient)
                .Include(p => p.Booking).ThenInclude(b => b.Doctor)
                .FirstOrDefaultAsync(p => p.Id == request.PaymentId, cancellationToken);

            if (payment == null || payment.Booking == null)
                throw new KeyNotFoundException("Payment or associated booking not found.");

            if (payment.Booking.Patient.UserId != request.CurrentUserId && payment.Booking.Doctor.UserId != request.CurrentUserId)
                throw new UnauthorizedAccessException("You are not authorized to refund this payment.");

            payment.Status = PaymentStatus.Cancelled;
            payment.Booking.BookingStatus = BookingStatus.Cancelled;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

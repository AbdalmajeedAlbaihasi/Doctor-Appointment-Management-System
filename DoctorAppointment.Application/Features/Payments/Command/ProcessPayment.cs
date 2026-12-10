using MediatR;
using DoctorAppointment.Application.DTOs;
using DoctorAppointment.Domain.Enums;
using DoctorAppointment.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using DoctorAppointment.Domain.Entities;

namespace DoctorAppointment.Application.Features.Payments.Command
{
    public record ProcessPaymentCommand(int BookingId, decimal Amount, PaymentMethod Method, int CurrentUserId) : IRequest<PaymentResponseDto>;

    public class ProcessPaymentCommandHandler : IRequestHandler<ProcessPaymentCommand, PaymentResponseDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly INotificationService _notification;
        public ProcessPaymentCommandHandler(IApplicationDbContext context, INotificationService notification)
        {
            _context = context;
            _notification = notification;
        }

        public async Task<PaymentResponseDto> Handle(ProcessPaymentCommand request, CancellationToken cancellationToken)
        {
            var booking = await _context.Bookings
                .Include(b => b.Patient)
                .Include(b => b.Doctor)
                .Include(b => b.Payments)
                .FirstOrDefaultAsync(b => b.Id == request.BookingId, cancellationToken);

            if (booking == null)
                throw new KeyNotFoundException("Booking not found.");

            if (booking.Patient.UserId != request.CurrentUserId)
                throw new UnauthorizedAccessException("You are not authorized to pay for this booking.");

            if (booking.BookingStatus == BookingStatus.Cancelled)
                throw new InvalidOperationException("Cannot process payment for a cancelled booking.");

            if (booking.Payments.Any(p => p.Status == PaymentStatus.Paid))
                throw new InvalidOperationException("This booking has already been paid for.");

            if (request.Amount < booking.Doctor.Price)
                throw new InvalidOperationException($"Invalid amount. Required fee is {booking.Doctor.Price}");

            var newPayment = new Payment
            {
                BookingId = booking.Id,
                Amount = request.Amount,
                Method = request.Method,
                Status = PaymentStatus.Paid
            };

            _context.Payments.Add(newPayment);
            booking.BookingStatus = BookingStatus.Confirmed;

            await _notification.CreateNotificationAsync(
                booking.PatientId,
                booking.DoctorId,
                "Booking Confirmed",
                "Your payment was successful and your booking is confirmed.",
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            return new PaymentResponseDto(
                booking.Id,
                booking.BookingStatus,
                newPayment.Amount,
                newPayment.Status,
                newPayment.Method
            );
        }
    }
}

using DoctorAppointment.Application.Common.Interfaces;
using DoctorAppointment.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Application.Features.Bookings.Command
{
    public record UpdateBookingStatusCommand(int BookingId, BookingStatus Status, int CurrentUserId) : IRequest<bool>;

    public class UpdateBookingStatusCommandHandler : IRequestHandler<UpdateBookingStatusCommand, bool>
    {
        private readonly IApplicationDbContext _context;
        private readonly INotificationService _notification;
        public UpdateBookingStatusCommandHandler(IApplicationDbContext context, INotificationService notification)
        {
            _context = context;
            _notification = notification;
        }

        public async Task<bool> Handle(UpdateBookingStatusCommand request, CancellationToken cancellationToken)
        {
            var booking = await _context.Bookings
                .Include(b => b.Patient)
                .Include(b => b.Doctor)
                .FirstOrDefaultAsync(b => b.Id == request.BookingId, cancellationToken);

            if (booking == null)
                throw new KeyNotFoundException("That Booking not found.");

            if (booking.Patient.UserId != request.CurrentUserId && booking.Doctor.UserId != request.CurrentUserId)
                throw new UnauthorizedAccessException("You are not authorized to update this booking.");

            booking.BookingStatus = request.Status;

            if (request.Status == BookingStatus.Cancelled)
            {
                await _notification.CreateNotificationAsync(
                    booking.PatientId,
                    booking.DoctorId,
                    "Booking Cancelled",
                    "Your appointment has been cancelled.",
                    cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}

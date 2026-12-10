using DoctorAppointment.Application.Common.Interfaces;
using DoctorAppointment.Application.DTOs;
using DoctorAppointment.Domain.Entities;
using DoctorAppointment.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Application.Features.Bookings.Command
{

    // that is what controller's  gonna send (request)
    public record CreateBookingCommand(int PatientUserId, int DoctorId, DateTime BookingDate, PaymentMethod PaymentMethod)
    : IRequest<BookingResponseDto>;


    // that is the handler
    public class CreateBookingCommandHandler:IRequestHandler<CreateBookingCommand, BookingResponseDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly INotificationService _notification;
        public CreateBookingCommandHandler(IApplicationDbContext context, INotificationService notification)
        {
            _context=context;
            _notification=notification;
        }


        public async Task<BookingResponseDto> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
        {
            // find patient
            var patient=await _context.Patients.FirstOrDefaultAsync(p => p.UserId==request.PatientUserId, cancellationToken);
            if(patient==null)
                throw new KeyNotFoundException("Patient not found.");


            // find doc
            var doctor=await _context.Doctors.Include(d=>d.User).FirstOrDefaultAsync(d => d.Id==request.DoctorId, cancellationToken);
            if(doctor==null)   
                throw new KeyNotFoundException("Doctor not found.");
            


            // check availability slot
            var isDocAvailable=await _context.AvailabilitySlots.AnyAsync(s=>s.DoctorId==doctor.Id &&
            !s.IsDeleted &&
            s.StartTime<=request.BookingDate && s.EndTime>request.BookingDate, cancellationToken);
            if(!isDocAvailable)
                throw new InvalidOperationException("Doctor is not available at the selected schedule time.");

            
            // create booking
            var newBooking=new Booking
            {
                PatientId=patient.Id,
                DoctorId=doctor.Id,
                BookingDate=request.BookingDate,
                PaymentMethod=request.PaymentMethod,
                BookingStatus=BookingStatus.Pending

            };
            _context.Bookings.Add(newBooking);

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                throw new InvalidOperationException("Time slot is no longer available. Please choose another time.");
            }

            await _notification.CreateNotificationAsync(
                newBooking.PatientId,
                newBooking.DoctorId,
                "Booking Created",
                "Your appointment has been created successfully.",
                cancellationToken);

            return new BookingResponseDto(
                newBooking.Id,
                doctor.Id,
                doctor.FullName??"Doctor",
                newBooking.BookingDate,
                newBooking.PaymentMethod,
                newBooking.BookingStatus,
                PaymentStatus.Pending
            );

        }





    }
}
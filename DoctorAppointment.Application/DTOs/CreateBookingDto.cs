using DoctorAppointment.Domain.Enums;

namespace DoctorAppointment.Application.DTOs
{
    public record CreateBookingDto(
        int DoctorId, DateTime BookingDate, PaymentMethod Method
    );
}   
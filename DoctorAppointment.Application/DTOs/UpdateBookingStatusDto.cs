using DoctorAppointment.Domain.Enums;

namespace DoctorAppointment.Application.DTOs
{
    public record UpdateBookingStatusDto(BookingStatus Status);
}
using DoctorAppointment.Domain.Enums;

namespace DoctorAppointment.Application.DTOs
{
    public record PaymentResponseDto(
        int BookingId, BookingStatus BookingStatus, decimal Amount, PaymentStatus PaymentStatus, PaymentMethod PaymentMethod
    );
}
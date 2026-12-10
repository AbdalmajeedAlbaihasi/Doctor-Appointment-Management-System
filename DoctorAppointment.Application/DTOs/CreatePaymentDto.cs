using DoctorAppointment.Domain.Enums;

namespace DoctorAppointment.Application.DTOs
{
    public record CreatePaymentDto(
        int BookingId, decimal Amount, PaymentMethod PaymentMethod
    );
}
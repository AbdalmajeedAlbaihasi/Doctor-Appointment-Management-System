using DoctorAppointment.Domain.Enums;

namespace DoctorAppointment.Application.DTOs
{
    public record BookingResponseDto(
        int BookingId, int DoctorId, string DoctorName, DateTime BookingDate, PaymentMethod Method, BookingStatus BookingStatus
        , PaymentStatus PaymentStatus        
    );
}
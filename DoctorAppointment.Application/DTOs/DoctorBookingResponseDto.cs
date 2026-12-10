using DoctorAppointment.Domain.Enums;

namespace DoctorAppointment.Application.DTOs
{
    public record DoctorBookingResponseDto(
        int BookingId, int PatientId, string PatientName, DateTime BookingDate, PaymentMethod Method, BookingStatus BookingStatus
        , PaymentStatus PaymentStatus        
    );
}
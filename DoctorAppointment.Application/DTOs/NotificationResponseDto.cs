namespace DoctorAppointment.Application.DTOs
{
    public record NotificationDto(
        int Id, string? Title, string? Content, bool IsRead
    );
}
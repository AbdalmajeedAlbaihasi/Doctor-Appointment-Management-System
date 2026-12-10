namespace DoctorAppointment.Application.DTOs
{
    public record ChatResponseDto(int Id, string Message, DateTime TimeStamp, bool IsRead, int SenderId);
}
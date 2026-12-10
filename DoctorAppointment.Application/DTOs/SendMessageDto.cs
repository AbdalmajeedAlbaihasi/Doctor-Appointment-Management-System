// it will get sender, receiver, message or letter or content

namespace DoctorAppointment.Application.DTOs
{
    public record SendMessageDto(int SenderId, int ReceiverId, string Message);
}
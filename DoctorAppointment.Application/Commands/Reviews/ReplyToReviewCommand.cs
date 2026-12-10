
namespace DoctorAppointment.Application.Commands.Reviews
{
    public record ReplyToReviewCommand(int ReviewId, string Comment, string UserId);
}

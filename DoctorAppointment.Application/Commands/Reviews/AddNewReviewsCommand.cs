namespace DoctorAppointment.Application.Commands.Reviews
{
    public record AddNewReviewsCommand(int DoctorId, int BookingId, int Rating, string Comment,string UserId);

}

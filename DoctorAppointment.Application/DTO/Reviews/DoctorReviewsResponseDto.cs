
namespace DoctorAppointment.Application.DTO.Reviews
{
    public class DoctorReviewsResponseDto
    {
        public int DoctorId { get; set; }
        public int TotalReviews { get; set; }
        public double AverageRating { get; set; }
        public List<DoctorReviewDto> Reviews { get; set; } = new();
    }

    public class DoctorReviewDto
    {
        public int Id { get; set; }
        public string PatientName { get; set; } = "Anonymous Patient";
        public int? Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public ReviewReplyDto? Reply { get; set; }
    }

    public class ReviewReplyDto
    {
        public int Id { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

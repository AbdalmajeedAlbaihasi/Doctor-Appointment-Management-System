
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTO.Reviews
{
    public class ReplyToReviewDto
    {
        [Required(ErrorMessage = "Comment is required.")]
        [MaxLength(500, ErrorMessage = "Comment cannot exceed 500 characters.")]
        public string Comment { get; set; } = string.Empty;
    }
}

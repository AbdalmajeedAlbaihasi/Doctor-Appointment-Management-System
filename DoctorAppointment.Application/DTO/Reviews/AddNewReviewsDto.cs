using DoctorAppointment.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTO.Reviews
{
    public class AddNewReviewsDto
    {
        [Required(ErrorMessage = "DoctorId is required.")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "BookingId is required.")]
        public int BookingId { get; set; }

        [Required(ErrorMessage = "Rating is required.")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Comment is required.")]
        [MaxLength(500, ErrorMessage = "Comment cannot exceed 500 characters.")]
        public string Comment { get; set; } = string.Empty;
    }
}

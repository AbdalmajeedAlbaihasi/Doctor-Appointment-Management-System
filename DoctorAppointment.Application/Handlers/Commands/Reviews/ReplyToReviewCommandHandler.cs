
using DoctorAppointment.Application.Commands.Reviews;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Domain.Entities;

namespace DoctorAppointment.Application.Handlers.Commands.Reviews
{
    public class ReplyToReviewCommandHandler
    {
        private readonly IReviewRepository _reviewRepository;

        public ReplyToReviewCommandHandler(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<Result<int>> Handle(ReplyToReviewCommand command)
        {
            if (command.ReviewId <= 0)
                return Result<int>.Fail(ErrorType.Validation, "Invalid review ID.");

            if (string.IsNullOrWhiteSpace(command.Comment))
                return Result<int>.Fail(ErrorType.Validation, "Comment is required.");

            if (command.Comment.Trim().Length > 500)
                return Result<int>.Fail(ErrorType.Validation, "Comment cannot exceed 500 characters.");

            if (!int.TryParse(command.UserId, out int userId))
                return Result<int>.Fail(ErrorType.Validation, "Invalid user ID.");

            var doctor = await _reviewRepository.GetDoctorByUserIdAsync(userId);

            if (doctor is null)
                return Result<int>.Fail(ErrorType.NotFound, "Doctor profile not found.");

            var review = await _reviewRepository.GetReviewByIdAsync(command.ReviewId);

            if (review is null || review.DoctorId != doctor.Id)
                return Result<int>.Fail(ErrorType.NotFound, "Review not found.");

            if (await _reviewRepository.ReplyExistsAsync(review.Id))
                return Result<int>.Fail(ErrorType.Conflict, "Doctor already replied to this review.");

            var reply = new Review
            {
                PatientId = review.PatientId,
                DoctorId = doctor.Id,
                BookingId = review.BookingId,
                ParentReviewId = review.Id,
                Rating = null,
                Comment = command.Comment.Trim(),
                CreatedBy = command.UserId
            };

            var id = await _reviewRepository.AddNewReview(reply);
            return Result<int>.Ok(id);
        }
    }
}

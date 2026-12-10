using DoctorAppointment.Application.Commands.Reviews;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO.Reviews;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Domain.Entities;
using DoctorAppointment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DoctorAppointment.Application.Handlers.Commands.Reviews
{
    public class AddNewReviewsCommandHandler
    {
        private readonly IReviewRepository _reviewRepository;
        public AddNewReviewsCommandHandler(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }



        public async Task<Result<int>> Handle(AddNewReviewsCommand command)
        {
            if (command.BookingId <= 0 || command.DoctorId <= 0)
                return Result<int>.Fail(ErrorType.Validation, "Invalid booking or doctor ID.");

            if (command.Rating < 1 || command.Rating > 5)
                return Result<int>.Fail(ErrorType.Validation, "Rating must be between 1 and 5.");

            if (string.IsNullOrWhiteSpace(command.Comment))
                return Result<int>.Fail(ErrorType.Validation, "Comment is required.");

            if (command.Comment.Trim().Length > 500)
                return Result<int>.Fail(ErrorType.Validation, "Comment cannot exceed 500 characters.");

            if (!int.TryParse(command.UserId, out int userId))
                return Result<int>.Fail(ErrorType.Validation, "Invalid user identity.");

            var booking = await _reviewRepository.GetBookingAsync(command.BookingId);

            if (booking is null || booking.Patient.UserId != userId)
                return Result<int>.Fail(ErrorType.NotFound, "Booking not found.");

            if (booking.DoctorId != command.DoctorId)
                return Result<int>.Fail(ErrorType.Validation, "Doctor does not match the booking.");

            if (booking.BookingStatus != BookingStatus.Completed)
                return Result<int>.Fail(ErrorType.Conflict, "Booking is not completed.");

            if (await _reviewRepository.ReviewExistsAsync(command.BookingId))
                return Result<int>.Fail(ErrorType.Conflict, "Booking already has a review.");

            var review = new Review
            {
                BookingId = booking.Id,
                PatientId = booking.PatientId,
                DoctorId = booking.DoctorId,
                Rating = command.Rating,
                Comment = command.Comment.Trim(),
                CreatedBy = command.UserId
            };

            var id = await _reviewRepository.AddNewReview(review);
            return Result<int>.Ok(id);
        }

    }
}

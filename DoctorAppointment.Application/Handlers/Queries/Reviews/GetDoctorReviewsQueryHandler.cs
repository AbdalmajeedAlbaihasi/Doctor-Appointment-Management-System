
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO.Reviews;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Application.Queries.Reviews;

namespace DoctorAppointment.Application.Handlers.Queries.Reviews
{
    public class GetDoctorReviewsQueryHandler
    {
        private readonly IReviewRepository _reviewRepository;

        public GetDoctorReviewsQueryHandler(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<Result<DoctorReviewsResponseDto>> Handle(GetDoctorReviewsQuery query)
        {
            if (query.DoctorId <= 0)
                return Result<DoctorReviewsResponseDto>.Fail(ErrorType.Validation, "Invalid doctor ID.");

            if (!await _reviewRepository.DoctorExistsAsync(query.DoctorId))
                return Result<DoctorReviewsResponseDto>.Fail(ErrorType.NotFound, "Doctor not found.");

            var reviews = await _reviewRepository.GetDoctorReviewsAsync(query.DoctorId);

            var response = new DoctorReviewsResponseDto
            {
                DoctorId = query.DoctorId,
                TotalReviews = reviews.Count,
                AverageRating = Math.Round(reviews.Average(r => (double?)r.Rating) ?? 0, 2),

                Reviews = reviews.Select(r => new DoctorReviewDto
                {
                    Id = r.Id,
                    PatientName = r.Patient?.User?.FullName ?? "Patient",
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt,
                    Reply = r.Replies.Select(reply => new ReviewReplyDto
                    {
                        Id = reply.Id,
                        Comment = reply.Comment,
                        CreatedAt = reply.CreatedAt
                    }).FirstOrDefault()
                }).ToList()
            };

            return Result<DoctorReviewsResponseDto>.Ok(response);
        }
    }
}

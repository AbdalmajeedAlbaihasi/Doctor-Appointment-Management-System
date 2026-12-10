
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.Commands.Reviews;
using DoctorAppointment.Application.DTO.Reviews;
using DoctorAppointment.Application.Handlers.Commands.Reviews;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using DoctorAppointment.Application.Queries.Reviews;
using DoctorAppointment.Application.Handlers.Queries.Reviews;

namespace DoctorAppointment.API.Controllers
{
    [ApiController]
    [Route("api/reviews")]
    public class DoctorReviewsController : ControllerBase
    {
        private readonly AddNewReviewsCommandHandler _addNewReviewsCommand;
        private readonly ReplyToReviewCommandHandler _replyToReviewCommand;
        private readonly GetDoctorReviewsQueryHandler _getDoctorReviewsQuery;

        public DoctorReviewsController(AddNewReviewsCommandHandler addNewReviewsCommand, ReplyToReviewCommandHandler replyToReviewCommand, GetDoctorReviewsQueryHandler getDoctorReviewsQuery)
        {
            _addNewReviewsCommand = addNewReviewsCommand;
            _replyToReviewCommand = replyToReviewCommand;
            _getDoctorReviewsQuery = getDoctorReviewsQuery;
        }


        [HttpPost]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> AddNewReviews([FromBody] AddNewReviewsDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return ErrorResponse(ErrorType.Unauthorized, "User identity claim is missing.");

            var result = await _addNewReviewsCommand.Handle(new AddNewReviewsCommand(dto.DoctorId, dto.BookingId, dto.Rating, dto.Comment, userId));
            if (!result.IsSuccess) return ErrorResponse(result.ErrorType, result.Error);

            return StatusCode(201, ApiResponse<object>.Ok(new { id = result.Value }, "Review created successfully."));
        }

        [HttpPost("{reviewId:int}/reply")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> ReplyToReview(int reviewId, [FromBody] ReplyToReviewDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return ErrorResponse(ErrorType.Unauthorized, "User identity claim is missing.");

            var result = await _replyToReviewCommand.Handle(new ReplyToReviewCommand(reviewId, dto.Comment, userId));
            if (!result.IsSuccess) return ErrorResponse(result.ErrorType, result.Error);

            return StatusCode(201, ApiResponse<object>.Ok(new { id = result.Value }, "Reply created successfully."));
        }


        [HttpGet("/api/doctors/{doctorId:int}/reviews")]
        [AllowAnonymous]
        public async Task<IActionResult> GetDoctorReviews(int doctorId)
        {
            var result = await _getDoctorReviewsQuery.Handle(new GetDoctorReviewsQuery(doctorId));
            if (!result.IsSuccess) return ErrorResponse(result.ErrorType, result.Error);

            return Ok(ApiResponse<DoctorReviewsResponseDto>.Ok(result.Value!, "Reviews retrieved successfully."));
        }




        private IActionResult ErrorResponse(ErrorType? type, string? message) => type switch
        {
            ErrorType.Validation => BadRequest(ApiResponse<object>.Fail(message ?? "Validation error.")),
            ErrorType.NotFound => NotFound(ApiResponse<object>.Fail(message ?? "Resource not found.")),
            ErrorType.Conflict => Conflict(ApiResponse<object>.Fail(message ?? "Conflict detected.")),
            ErrorType.Unauthorized => Unauthorized(ApiResponse<object>.Fail(message ?? "Unauthorized access.")),
            _ => StatusCode(500, ApiResponse<object>.Fail("Unexpected internal error."))
        };

    }
}

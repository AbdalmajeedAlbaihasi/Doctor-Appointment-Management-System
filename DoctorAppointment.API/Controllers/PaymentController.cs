using System.Security.Claims;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTOs;
using DoctorAppointment.Application.Features.Payments.Command;
using DoctorAppointment.Application.Features.Payments.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointment.API.Controllers
{
    [ApiController]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PaymentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("api/payments")]
        public async Task<IActionResult> ProcessPayment([FromBody] CreatePaymentDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userId, out var currentUserId))
                return Unauthorized(ApiResponse<object>.Fail("Unauthorized access."));

            var command = new ProcessPaymentCommand(dto.BookingId, dto.Amount, dto.PaymentMethod, currentUserId);
            var result = await _mediator.Send(command);
            return Ok(ApiResponse<PaymentResponseDto>.Ok(result, "Payment processed successfully."));
        }

        [HttpGet("api/bookings/{bookingId}/payment")]
        public async Task<IActionResult> GetPaymentByBookingId(int bookingId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userId, out var currentUserId))
                return Unauthorized(ApiResponse<object>.Fail("Unauthorized access."));

            var result = await _mediator.Send(new GetPaymentByBookingIdQuery(bookingId, currentUserId));
            return Ok(ApiResponse<PaymentResponseDto>.Ok(result, "Payment retrieved successfully."));
        }

        [HttpPost("api/payments/{id}/refund")]
        public async Task<IActionResult> RefundPayment(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userId, out var currentUserId))
                return Unauthorized(ApiResponse<object>.Fail("Unauthorized access."));

            var result = await _mediator.Send(new RefundPaymentCommand(id, currentUserId));
            return Ok(ApiResponse<bool>.Ok(result, "Payment refunded successfully."));
        }
    }
}

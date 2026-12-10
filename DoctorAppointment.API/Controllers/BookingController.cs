using System.Security.Claims;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTOs;
using DoctorAppointment.Application.Features.Bookings.Command;
using DoctorAppointment.Application.Features.Bookings.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointment.API.Controllers
{
    [ApiController]
    [Authorize]
    public class BookingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BookingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("api/bookings")]
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userId, out var patientUserId))
                return Unauthorized(ApiResponse<object>.Fail("Unauthorized access."));

            var command = new CreateBookingCommand(patientUserId, dto.DoctorId, dto.BookingDate, dto.Method);
            var result = await _mediator.Send(command);
            return Ok(ApiResponse<BookingResponseDto>.Ok(result, "Booking created successfully."));
        }

        [HttpGet("api/patient/bookings")]
        public async Task<IActionResult> GetPatientBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userId, out var patientUserId))
                return Unauthorized(ApiResponse<object>.Fail("Unauthorized access."));

            var result = await _mediator.Send(new GetPatientBookingsQuery(patientUserId));
            return Ok(ApiResponse<IEnumerable<BookingResponseDto>>.Ok(result, "Patient bookings retrieved successfully."));
        }

        [HttpGet("api/doctor/bookings")]
        public async Task<IActionResult> GetDoctorBookings([FromQuery] DateTime? date)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userId, out var doctorUserId))
                return Unauthorized(ApiResponse<object>.Fail("Unauthorized access."));

            var result = await _mediator.Send(new GetDoctorBookingsQuery(doctorUserId, date));
            return Ok(ApiResponse<IEnumerable<DoctorBookingResponseDto>>.Ok(result, "Doctor bookings retrieved successfully."));
        }

        [HttpPut("api/bookings/{id}/status")]
        public async Task<IActionResult> UpdateBookingStatus(int id, [FromBody] UpdateBookingStatusDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userId, out var currentUserId))
                return Unauthorized(ApiResponse<object>.Fail("Unauthorized access."));

            var result = await _mediator.Send(new UpdateBookingStatusCommand(id, dto.Status, currentUserId));
            return Ok(ApiResponse<bool>.Ok(result, "Booking status updated successfully."));
        }
    }
}

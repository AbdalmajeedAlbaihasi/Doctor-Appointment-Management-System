using System.Security.Claims;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTOs;
using DoctorAppointment.Application.Features.Chats.Command;
using DoctorAppointment.Application.Features.Chats.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointment.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ChatController(IMediator mediator) { _mediator = mediator; }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessageController([FromBody] SendMessageDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userId, out var senderId))
                return Unauthorized(ApiResponse<object>.Fail("Unauthorized access."));

            var command = new SendMessageCommand(senderId, dto.ReceiverId, dto.Message);
            var result = await _mediator.Send(command);
            return Ok(ApiResponse<bool>.Ok(result, "Message sent successfully."));
        }

        [HttpGet("messages")]
        public async Task<IActionResult> GetChatHistory([FromQuery] int otherUserId)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var currentUser))
                return Unauthorized(ApiResponse<object>.Fail("Unauthorized access."));

            var query = new GetChatHistoryQuery(currentUser, otherUserId);
            var result = await _mediator.Send(query);
            return Ok(ApiResponse<IEnumerable<ChatResponseDto>>.Ok(result, "Chat messages retrieved successfully."));
        }

        [HttpPut("mark-as-read/{otherUserId}")]
        public async Task<IActionResult> MarkMessagesAsRead(int otherUserId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userId, out var currentUser))
                return Unauthorized(ApiResponse<object>.Fail("Unauthorized access."));

            var command = new MarkMessagesAsReadCommand(currentUser, otherUserId);
            var result = await _mediator.Send(command);
            return Ok(ApiResponse<bool>.Ok(result, "Messages marked as read."));
        }
    }
}

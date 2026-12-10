using DoctorAppointment.Application.Common.Interfaces;
using DoctorAppointment.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Application.Features.Chats.Queries
{
    // build the request
    public record GetChatHistoryQuery(int CurrentUserId, int OtherUserId) : IRequest<IEnumerable<ChatResponseDto>>;


    // build the handler
    public class GetChatHistoryQueryHandler : IRequestHandler<GetChatHistoryQuery, IEnumerable<ChatResponseDto>>
    {
        private readonly IApplicationDbContext _context;
        public GetChatHistoryQueryHandler(IApplicationDbContext context) { _context = context; }

        public async Task<IEnumerable<ChatResponseDto>> Handle(GetChatHistoryQuery request, CancellationToken cancellationToken)
        {
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == request.CurrentUserId || d.UserId == request.OtherUserId, cancellationToken);
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == request.CurrentUserId || p.UserId == request.OtherUserId, cancellationToken);

            if (doctor == null) throw new KeyNotFoundException("Doctor not found.");
            if (patient == null) throw new KeyNotFoundException("Patient not found.");
            
            var chat = await _context.ChatMessages.Where(c => c.PatientId == patient.Id && c.DoctorId == doctor.Id).OrderBy(c => c.TimeStamp)
                .ToListAsync(cancellationToken);

            if (!chat.Any()) return new List<ChatResponseDto>(); 

            return chat.Select(c => new ChatResponseDto(
                c.Id,c.Message,c.TimeStamp,c.IsRead,c.SenderId
            ));
        }
    }
}
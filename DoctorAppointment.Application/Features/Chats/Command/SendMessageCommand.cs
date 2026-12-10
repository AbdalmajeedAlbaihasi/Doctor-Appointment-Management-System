using DoctorAppointment.Application.Common.Interfaces;
using DoctorAppointment.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Application.Features.Chats.Command
{
    // build the request that would carry sender id, receiver id, message
    public record SendMessageCommand(int SenderId, int ReceiverId, string Message):IRequest<bool>;


    // builder the handler
    public class SendMessageCommandHandler : IRequestHandler<SendMessageCommand, bool>
    {
        private readonly IApplicationDbContext _context;
        private readonly INotificationService _notification;
        public SendMessageCommandHandler(IApplicationDbContext context, INotificationService notification)
        {
            _context=context;
            _notification=notification;
        }


        public async Task<bool> Handle(SendMessageCommand request, CancellationToken cancellationToken)
        {
            // find patient
            var patient=await _context.Patients.FirstOrDefaultAsync(p=>p.UserId==request.SenderId || p.UserId==request.ReceiverId);

            // find doctor
            var doctor=await _context.Doctors.FirstOrDefaultAsync(d=>d.UserId==request.SenderId || d.UserId==request.ReceiverId);
            
            if (patient == null || doctor == null)
                throw new KeyNotFoundException("Invalid Sender or Receiver.");
        
            var chat = new Chat
            {
                PatientId=patient.Id,
                DoctorId=doctor.Id,
                Message=request.Message,
                IsRead=false,
                TimeStamp=DateTime.UtcNow,
                SenderId=request.SenderId
            };  

            _context.ChatMessages.Add(chat);

            await _notification.CreateNotificationAsync(patient.Id,doctor.Id,"New Message","You have received a new message.",
            cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        
    }
}
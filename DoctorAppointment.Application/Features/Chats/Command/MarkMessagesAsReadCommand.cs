using System.Security.Cryptography.X509Certificates;
using DoctorAppointment.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace DoctorAppointment.Application.Features.Chats.Command
{
    // build the request
    public record MarkMessagesAsReadCommand(int currentUser, int otherUser):IRequest<bool>;

    // the handler
    public class MarkMessagesAsReadCommandHandler:IRequestHandler<MarkMessagesAsReadCommand, bool>
    {
        private readonly IApplicationDbContext _context;
        public MarkMessagesAsReadCommandHandler(IApplicationDbContext context){ _context=context; }


        public async Task<bool> Handle(MarkMessagesAsReadCommand request, CancellationToken cancellationToken)
        {
            // find patient
            var patient=await _context.Patients.FirstOrDefaultAsync(p=>p.UserId==request.currentUser || 
            p.UserId==request.otherUser, cancellationToken);

            // find doct using currentUserId or otherUser
            var doctor=await _context.Doctors.FirstOrDefaultAsync(d=>d.UserId==request.currentUser || 
            d.UserId==request.otherUser, cancellationToken);
        
        
            // if patient or doc not found, return not found exce
            if(patient==null || doctor==null)
                throw new KeyNotFoundException("Doctor or Patient not found.");



            var chats=await _context.ChatMessages.Where(c=>c.PatientId==patient.Id && c.DoctorId==doctor.Id
            && c.SenderId == request.otherUser)
            .ToListAsync(cancellationToken); 

            if(chats.Count==0)
                return false;
            
            // for loop: turn each IsRead to true
            foreach(var chat in chats)
            {
                chat.IsRead=true;
            }


            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }

}
using DoctorAppointment.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Application.Features.Notifications.Commands
{
    public record MarkNotificationAsReadCommand(int CurrentUserId, int NotificationId) : IRequest<bool>;

    public class MarkNotificationAsReadCommandHandler : IRequestHandler<MarkNotificationAsReadCommand, bool>
    {
        private readonly IApplicationDbContext _context;
        public MarkNotificationAsReadCommandHandler(IApplicationDbContext context){ _context=context; }


        public async Task<bool> Handle(MarkNotificationAsReadCommand request, CancellationToken cancellationToken)
        {
            var notification=await _context.Notifications.FindAsync(request.NotificationId);
            if(notification==null)
                throw new KeyNotFoundException("Notification not found.");
            
            var patient=await _context.Patients.AnyAsync(p=>p.Id==notification.PatientId && p.UserId==request.CurrentUserId);
            var doctor=await _context.Doctors.AnyAsync(d=>d.Id==notification.DoctorId && d.UserId==request.CurrentUserId);
            

            if(!patient && !doctor)
                throw new UnauthorizedAccessException("You are not authorized to read this notification.");
        
            notification.IsRead=true;
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

    }
}
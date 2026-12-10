using System.Net.Http.Headers;
using DoctorAppointment.Application.Common.Interfaces;
using DoctorAppointment.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Application.Features.Notifications.Queries
{
    // request
    public record GetNotificationsQuery(int CurrentUserId) : IRequest<IEnumerable<NotificationDto>>;
    // handler
    public class GetNotificationQueryHandler:IRequestHandler<GetNotificationsQuery, IEnumerable<NotificationDto>>
    {
        private readonly IApplicationDbContext _context;
        public GetNotificationQueryHandler(IApplicationDbContext context){ _context=context; }


        public async Task<IEnumerable<NotificationDto>> Handle(GetNotificationsQuery request, CancellationToken cancellationToken)
        {
            int? patientId = (await _context.Patients.FirstOrDefaultAsync(p => p.UserId == request.CurrentUserId))?.Id;
            int? doctorId = (await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == request.CurrentUserId))?.Id;

            if (patientId == null && doctorId == null)
                throw new KeyNotFoundException("User profile not found.");

            var notifications = await _context.Notifications
                .Where(n => (patientId != null && n.PatientId == patientId) || (doctorId != null && n.DoctorId == doctorId))
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync(cancellationToken);

            return notifications.Select(n=>new NotificationDto(
                n.Id,n.Title,n.Content,n.IsRead
            ));

            
        }
    }
}




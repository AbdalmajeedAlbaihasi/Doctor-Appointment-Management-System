
using DoctorAppointment.Application.Common.Interfaces;
using DoctorAppointment.Domain.Entities;

public class NotificationService : INotificationService
{
    private readonly IApplicationDbContext _context;

    public NotificationService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task CreateNotificationAsync(int patientId, int doctorId, string title, string content, CancellationToken cancellationToken = default)
    {
        var notification = new Notification
        {
            PatientId = patientId,
            DoctorId = doctorId,
            Title = title,
            Content = content,
            IsRead = false
        };

        await _context.Notifications.AddAsync(
            notification, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }
}

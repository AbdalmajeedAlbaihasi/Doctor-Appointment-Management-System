
public interface INotificationService
{
    Task CreateNotificationAsync(
        int patientId,
        int doctorId,
        string title,
        string content,
        CancellationToken cancellationToken = default);
}

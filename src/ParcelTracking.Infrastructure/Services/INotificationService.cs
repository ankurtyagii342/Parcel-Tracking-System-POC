namespace ParcelTracking.Infrastructure.Services;

public interface INotificationService
{
    Task SendAsync(string message);
}
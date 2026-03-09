namespace ParcelTracking.Infrastructure.Services;

public class NotificationService : INotificationService
{
    public Task SendAsync(string message)
    {
        Console.WriteLine($"Notification Sent: {message}");

        return Task.CompletedTask;
    }
}
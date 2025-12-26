namespace NotificationService.Services;

public interface INotificationService
{
    Task SendNotificationAsync(string type, string recipient, string message);
}


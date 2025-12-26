namespace NotificationService.Services;

public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public Task SendNotificationAsync(string type, string recipient, string message)
    {
        // Simulação de envio de notificação
        // Em produção, aqui você integraria com serviços de email, SMS, push notifications, etc.
        _logger.LogInformation("Notificação enviada - Tipo: {Type}, Destinatário: {Recipient}, Mensagem: {Message}", 
            type, recipient, message);

        return Task.CompletedTask;
    }
}


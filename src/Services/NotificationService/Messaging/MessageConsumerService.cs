using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using NotificationService.Services;

namespace NotificationService.Messaging;

public class MessageConsumerService : BackgroundService
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<MessageConsumerService> _logger;
    private readonly IServiceProvider _serviceProvider;

    public MessageConsumerService(IConfiguration configuration, ILogger<MessageConsumerService> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;

        var factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
            Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
            UserName = configuration["RabbitMQ:UserName"] ?? "guest",
            Password = configuration["RabbitMQ:Password"] ?? "guest"
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        _channel.ExchangeDeclare(exchange: "microservices", type: ExchangeType.Topic, durable: true);
        
        var queueName = _channel.QueueDeclare("notification-service-queue", durable: true, exclusive: false, autoDelete: false).QueueName;
        
        // Escutar eventos de todos os serviços
        _channel.QueueBind(queue: queueName, exchange: "microservices", routingKey: "user.*");
        _channel.QueueBind(queue: queueName, exchange: "microservices", routingKey: "product.*");
        _channel.QueueBind(queue: queueName, exchange: "microservices", routingKey: "order.*");
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new EventingBasicConsumer(_channel);
        consumer.Received += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            var routingKey = ea.RoutingKey;

            _logger.LogInformation("Evento recebido: {RoutingKey} - {Message}", routingKey, message);

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

                var messageObj = JsonSerializer.Deserialize<JsonElement>(message);

                // Processar diferentes tipos de eventos
                switch (routingKey)
                {
                    case "user.created":
                        await notificationService.SendNotificationAsync(
                            "Email",
                            messageObj.GetProperty("Email").GetString() ?? "",
                            $"Bem-vindo, {messageObj.GetProperty("Name").GetString()}! Sua conta foi criada com sucesso."
                        );
                        break;

                    case "order.created":
                        await notificationService.SendNotificationAsync(
                            "Email",
                            $"user_{messageObj.GetProperty("UserId").GetInt32()}@example.com",
                            $"Seu pedido #{messageObj.GetProperty("OrderId").GetInt32()} foi criado com sucesso!"
                        );
                        break;

                    case "order.status.updated":
                        await notificationService.SendNotificationAsync(
                            "Email",
                            $"user_{messageObj.GetProperty("OrderId").GetInt32()}@example.com",
                            $"Status do seu pedido foi atualizado para: {messageObj.GetProperty("Status").GetString()}"
                        );
                        break;
                }

                _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar notificação");
                _channel.BasicNack(deliveryTag: ea.DeliveryTag, multiple: false, requeue: true);
            }
        };

        _channel.BasicConsume(queue: "notification-service-queue", autoAck: false, consumer: consumer);

        return Task.CompletedTask;
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }
}


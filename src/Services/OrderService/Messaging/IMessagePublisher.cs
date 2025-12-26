namespace OrderService.Messaging;

public interface IMessagePublisher
{
    Task PublishAsync(string routingKey, object message);
}


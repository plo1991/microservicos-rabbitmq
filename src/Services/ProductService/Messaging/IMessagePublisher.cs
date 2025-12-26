namespace ProductService.Messaging;

public interface IMessagePublisher
{
    Task PublishAsync(string routingKey, object message);
}


using LMOrders.Domain.Events;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace LMOrders.Infrastructure.Messaging;

public class RabbitMqEventPublisher : IPedidoEventPublisher, IDisposable
{
    private readonly IConnection _connection;
    private readonly IChannel _channel;
    private const string ExchangeName = "pedidos";
    private const string QueueName = "pedido-criado";

    public RabbitMqEventPublisher(string hostname)
    {
        var factory = new ConnectionFactory { HostName = hostname };
        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();
        
        _channel.ExchangeDeclareAsync(ExchangeName, ExchangeType.Direct, durable: true).GetAwaiter().GetResult();
        _channel.QueueDeclareAsync(QueueName, durable: true, exclusive: false, autoDelete: false).GetAwaiter().GetResult();
        _channel.QueueBindAsync(QueueName, ExchangeName, QueueName).GetAwaiter().GetResult();
    }

    public async Task PublishPedidoCriadoAsync(PedidoCriadoEvent evento)
    {
        var message = JsonSerializer.Serialize(evento);
        var body = Encoding.UTF8.GetBytes(message);

        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json"
        };

        await _channel.BasicPublishAsync(
            exchange: ExchangeName,
            routingKey: QueueName,
            mandatory: true,
            basicProperties: properties,
            body: body);
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
    }
}

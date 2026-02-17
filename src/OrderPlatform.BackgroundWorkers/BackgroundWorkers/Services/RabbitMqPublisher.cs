using RabbitMQ.Client;
using System.Text;
namespace OrderPlatform.BackgroundWorkers.BackgroundWorkers.Services
{
    public class RabbitMqPublisher : IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;

        public RabbitMqPublisher(string host)
        {
            var factory = new ConnectionFactory()
            {
                HostName = host
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.ExchangeDeclare(
                exchange: "order-events",
                type: ExchangeType.Fanout,
                durable: true);
        }

        public void Publish(string messageType, string payload)
        {
            var body = Encoding.UTF8.GetBytes(payload);

            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true;
            properties.MessageId = Guid.NewGuid().ToString();
            properties.Type = messageType;

            _channel.BasicPublish(
                exchange: "order-events",
                routingKey: "",
                basicProperties: properties,
                body: body);
        }

        public void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
        }
    }
}
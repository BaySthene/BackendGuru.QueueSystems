
using System.Text.Json;
using Bus.Shared.Events;
using RabbitMQ.Client;

namespace Bus.Shared
{
    public class RabbitMqBusService(ServiceBusOption serviceBusOption) : IBusService
    {
        private IConnection? _connection;

        public async Task Init()
        {
            ConnectionFactory connectionFactory = new ConnectionFactory
            {
                Uri = new Uri(serviceBusOption.GetAmqConnectionString)
            };

            _connection = await connectionFactory.CreateConnectionAsync();
            var channel = await _connection!.CreateChannelAsync();
            await channel.ExchangeDeclareAsync("user.created.event-exchange", ExchangeType.Fanout, true, false, null);
            await channel.DisposeAsync();
        }


        public async Task PublishAsync<T>(T message) where T : BaseEvent
        {
            IChannel channel = await _connection!.CreateChannelAsync();
            var eventAsJsonData = JsonSerializer.Serialize(message);
            var body = System.Text.Encoding.UTF8.GetBytes(eventAsJsonData);
            var properties = new BasicProperties
            {
                Persistent = true
            };
            await channel.BasicPublishAsync("user.created.event-exchange", string.Empty, false, properties, body);

            await channel.DisposeAsync();
        }

        public async Task<IChannel> CreateChannelAsync()
        {
            return await _connection.CreateChannelAsync();
        }
    } 
}

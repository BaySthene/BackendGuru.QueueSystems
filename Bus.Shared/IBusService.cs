using Bus.Shared.Events;
using RabbitMQ.Client;

namespace Bus.Shared
{
    public interface IBusService
    {
        Task PublishAsync<T>(T message) where T : BaseEvent;
        Task<IChannel> CreateChannelAsync();
    }
}

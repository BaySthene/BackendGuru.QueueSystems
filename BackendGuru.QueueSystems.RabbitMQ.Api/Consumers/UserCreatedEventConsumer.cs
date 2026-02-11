using System.Text.Json;
using Bus.Shared;
using RabbitMQ.Client;
using System.Threading;
using Bus.Shared.Events;
using RabbitMQ.Client.Events;

namespace BackendGuru.QueueSystems.RabbitMQ.Api.Consumers
{
    public class UserCreatedEventConsumer(IBusService busService) : BackgroundService
    {
        private IChannel? _channel;

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            // RabbitMQ bağlantısı ve tüketici oluşturma işlemleri burada yapılır
            // Örneğin, RabbitMQ bağlantısı kurulur, kanal oluşturulur ve kuyruğa abone olunur

            _channel = await busService.CreateChannelAsync();
            await _channel!.QueueDeclareAsync("rabbitmq.api-user.created.event-queue", true, false, false, cancellationToken: cancellationToken);
            await _channel!.QueueBindAsync("rabbitmq.api-user.created.event-queue", "user.created.event-exchange", string.Empty, null, cancellationToken: cancellationToken);
            await base.StartAsync(cancellationToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            await _channel!.DisposeAsync();
            await base.StopAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            var consumer = new AsyncEventingBasicConsumer(_channel!);

            consumer.ReceivedAsync += Consumer_ReceivedAsync;

            await _channel!.BasicConsumeAsync("rabbitmq.api-user.created.event-queue", true, "user.created.event-consumer.tag",
                consumer, cancellationToken: stoppingToken);
        }

        private Task Consumer_ReceivedAsync(object sender, BasicDeliverEventArgs @event)
        {

            var eventAsJsonString = System.Text.Encoding.UTF8.GetString(@event.Body.ToArray());
            var userCreatedEvent = JsonSerializer.Deserialize<UserCreatedEvent>(eventAsJsonString);
            Console.WriteLine($"Received message: {userCreatedEvent.UserName}, {userCreatedEvent.Email}, messageId: {userCreatedEvent.MessageId}");
            return Task.CompletedTask;

        }
    }
}

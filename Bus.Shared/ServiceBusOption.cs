namespace Bus.Shared
{
    public class ServiceBusOption
    {
        public required RabbitMqOption RabbitMqOption { get; set; }

        public string GetAmqConnectionString => $"amqp://{RabbitMqOption.UserName}:{RabbitMqOption.Password}@{RabbitMqOption.HostName}/{RabbitMqOption.UserName}";
    }
}

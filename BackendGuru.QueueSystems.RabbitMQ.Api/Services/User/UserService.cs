using Bus.Shared;
using Bus.Shared.Events;

namespace BackendGuru.QueueSystems.RabbitMQ.Api.Services.User
{
    public class UserService(IBusService busService)
    {
        public async Task CreateUser()
        {
            await busService.PublishAsync(new UserCreatedEvent(1, "stheneboina", "muhammetkeskinxx@gmail.com", "5334308137"));
        }
    }
}

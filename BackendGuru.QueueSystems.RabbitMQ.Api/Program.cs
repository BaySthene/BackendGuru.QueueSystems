using BackendGuru.QueueSystems.RabbitMQ.Api.Consumers;
using BackendGuru.QueueSystems.RabbitMQ.Api.Services.User;
using Bus.Shared;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

builder.Services.Configure<ServiceBusOption>(
    builder.Configuration.GetSection(nameof(ServiceBusOption)));

builder.Services.AddSingleton<ServiceBusOption>(sp =>
{
    var optionsServiceBus = sp.GetRequiredService<IOptions<ServiceBusOption>>();
    return optionsServiceBus.Value;
});

builder.Services.AddSingleton<IBusService, RabbitMqBusService>(sp =>
{
    var serviceBusOption = sp.GetRequiredService<ServiceBusOption>();
    var rabbitMqBus = new RabbitMqBusService(serviceBusOption);
    rabbitMqBus.Init().Wait();
    return rabbitMqBus;
});

builder.Services.AddScoped<UserService>();
builder.Services.AddHostedService<UserCreatedEventConsumer>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapPost("/api/users", async (UserService userService) =>
{
    await userService.CreateUser();
    return Results.Ok();
});



app.Run();


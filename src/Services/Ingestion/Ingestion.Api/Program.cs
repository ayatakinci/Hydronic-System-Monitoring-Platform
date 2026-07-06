using Hydronic.Contracts;
using Ingestion.Api.Contracts;
using Ingestion.Api.Simulation;
using MassTransit;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMq:Host"] ?? "localhost", "/", h =>
        {
            h.Username(builder.Configuration["RabbitMq:Username"] ?? "guest");
            h.Password(builder.Configuration["RabbitMq:Password"] ?? "guest");
        });
    });
});

builder.Services.AddHostedService<SensorSimulatorService>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapPost("/api/readings", async (CreateReadingRequest request, IPublishEndpoint publishEndpoint) =>
{
    var reading = new SensorReadingRecorded(
        Guid.NewGuid(),
        request.DeviceId,
        request.Zone,
        request.TemperatureCelsius,
        request.FlowRateLitersPerMinute,
        DateTimeOffset.UtcNow);

    await publishEndpoint.Publish(reading);

    return Results.Accepted(value: reading);
});

app.Run();

using System.Text.Json.Serialization;
using Alerting.Api.Consumers;
using Alerting.Api.Contracts;
using Alerting.Api.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddDbContext<AlertingDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("AlertingDb")));

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<SensorReadingRecordedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMq:Host"] ?? "localhost", "/", h =>
        {
            h.Username(builder.Configuration["RabbitMq:Username"] ?? "guest");
            h.Password(builder.Configuration["RabbitMq:Password"] ?? "guest");
        });

        cfg.ReceiveEndpoint("alerting-sensor-readings", e =>
        {
            e.ConfigureConsumer<SensorReadingRecordedConsumer>(context);
        });
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AlertingDbContext>();
    db.Database.Migrate();
}

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/api/alerts", async (AlertingDbContext db, bool includeResolved = false) =>
{
    var query = db.Alerts.AsQueryable();

    if (!includeResolved)
        query = query.Where(a => a.IsActive);

    var alerts = await query
        .OrderByDescending(a => a.RaisedAtUtc)
        .Select(a => new AlertDto(a.Id, a.DeviceId, a.Zone, a.Type, a.Severity, a.TriggeringValue,
            a.Message, a.RaisedAtUtc, a.ResolvedAtUtc, a.IsActive))
        .ToListAsync();

    return Results.Ok(alerts);
});

app.Run();

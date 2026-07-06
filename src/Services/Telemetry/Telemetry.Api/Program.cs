using MassTransit;
using Microsoft.EntityFrameworkCore;
using Telemetry.Api.Consumers;
using Telemetry.Api.Contracts;
using Telemetry.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TelemetryDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TelemetryDb")));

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

        cfg.ReceiveEndpoint("telemetry-sensor-readings", e =>
        {
            e.ConfigureConsumer<SensorReadingRecordedConsumer>(context);
        });
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TelemetryDbContext>();
    db.Database.Migrate();
}

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/api/readings", async (
    TelemetryDbContext db,
    string? deviceId,
    DateTimeOffset? from,
    DateTimeOffset? to,
    int take = 200) =>
{
    take = Math.Clamp(take, 1, 1000);

    var query = db.Readings.AsQueryable();

    if (!string.IsNullOrWhiteSpace(deviceId))
        query = query.Where(r => r.DeviceId == deviceId);
    if (from is not null)
        query = query.Where(r => r.RecordedAtUtc >= from);
    if (to is not null)
        query = query.Where(r => r.RecordedAtUtc <= to);

    var readings = await query
        .OrderByDescending(r => r.RecordedAtUtc)
        .Take(take)
        .Select(r => new ReadingDto(r.Id, r.DeviceId, r.Zone, r.TemperatureCelsius, r.FlowRateLitersPerMinute, r.RecordedAtUtc))
        .ToListAsync();

    return Results.Ok(readings);
});

app.MapGet("/api/readings/latest", async (TelemetryDbContext db) =>
{
    // GroupBy...Select(First()) translates fine on its own, but EF Core can't translate
    // a DTO projection + OrderBy chained after it — so fetch the one-row-per-device
    // result first, then map/order client-side (the result set is tiny: one row/device).
    var latestPerDevice = await db.Readings
        .GroupBy(r => r.DeviceId)
        .Select(g => g.OrderByDescending(r => r.RecordedAtUtc).First())
        .ToListAsync();

    var latest = latestPerDevice
        .OrderBy(r => r.DeviceId)
        .Select(r => new ReadingDto(r.Id, r.DeviceId, r.Zone, r.TemperatureCelsius, r.FlowRateLitersPerMinute, r.RecordedAtUtc))
        .ToList();

    return Results.Ok(latest);
});

app.Run();

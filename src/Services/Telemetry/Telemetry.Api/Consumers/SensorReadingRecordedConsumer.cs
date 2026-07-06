using Hydronic.Contracts;
using MassTransit;
using Telemetry.Api.Data;

namespace Telemetry.Api.Consumers;

public class SensorReadingRecordedConsumer(TelemetryDbContext db) : IConsumer<SensorReadingRecorded>
{
    public async Task Consume(ConsumeContext<SensorReadingRecorded> context)
    {
        var message = context.Message;

        db.Readings.Add(new Reading
        {
            Id = message.ReadingId,
            DeviceId = message.DeviceId,
            Zone = message.Zone,
            TemperatureCelsius = message.TemperatureCelsius,
            FlowRateLitersPerMinute = message.FlowRateLitersPerMinute,
            RecordedAtUtc = message.RecordedAtUtc,
        });

        await db.SaveChangesAsync(context.CancellationToken);
    }
}

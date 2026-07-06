using Hydronic.Contracts;

namespace Ingestion.Api.Simulation;

public static class SensorReadingMapper
{
    public static SensorReadingRecorded ToEvent(VirtualDevice device, DateTimeOffset recordedAtUtc) =>
        new(
            Guid.NewGuid(),
            device.DeviceId,
            device.Zone,
            Math.Round(device.TemperatureCelsius, 1),
            Math.Round(device.FlowRateLitersPerMinute, 2),
            recordedAtUtc);
}

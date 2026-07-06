namespace Telemetry.Api.Data;

public class Reading
{
    public Guid Id { get; set; }
    public string DeviceId { get; set; } = default!;
    public string Zone { get; set; } = default!;
    public double TemperatureCelsius { get; set; }
    public double FlowRateLitersPerMinute { get; set; }
    public DateTimeOffset RecordedAtUtc { get; set; }
}

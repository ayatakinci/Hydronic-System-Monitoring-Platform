namespace Telemetry.Api.Contracts;

public sealed record ReadingDto(
    Guid Id,
    string DeviceId,
    string Zone,
    double TemperatureCelsius,
    double FlowRateLitersPerMinute,
    DateTimeOffset RecordedAtUtc);

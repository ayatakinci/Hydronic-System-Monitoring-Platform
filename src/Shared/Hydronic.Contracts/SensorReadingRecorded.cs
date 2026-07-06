namespace Hydronic.Contracts;

/// <summary>
/// Published by Ingestion whenever a sensor reading (real or simulated) is captured.
/// Telemetry and Alerting each consume this independently — Ingestion has no knowledge
/// of either.
/// </summary>
public sealed record SensorReadingRecorded(
    Guid ReadingId,
    string DeviceId,
    string Zone,
    double TemperatureCelsius,
    double FlowRateLitersPerMinute,
    DateTimeOffset RecordedAtUtc);

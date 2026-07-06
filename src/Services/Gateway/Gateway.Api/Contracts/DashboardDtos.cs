namespace Gateway.Api.Contracts;

// Deliberately not shared via a project reference to Telemetry/Alerting — the Gateway
// only needs to deserialize the shape of each service's public REST contract, not couple
// to its internal assembly. Field names mirror each service's own DTO.

public sealed record ReadingSummaryDto(
    Guid Id,
    string DeviceId,
    string Zone,
    double TemperatureCelsius,
    double FlowRateLitersPerMinute,
    DateTimeOffset RecordedAtUtc);

public sealed record AlertSummaryDto(
    Guid Id,
    string DeviceId,
    string Zone,
    string Type,
    string Severity,
    double TriggeringValue,
    string Message,
    DateTimeOffset RaisedAtUtc,
    DateTimeOffset? ResolvedAtUtc,
    bool IsActive);

public sealed record DashboardSummaryDto(
    IReadOnlyList<ReadingSummaryDto> LatestReadings,
    IReadOnlyList<AlertSummaryDto> ActiveAlerts);

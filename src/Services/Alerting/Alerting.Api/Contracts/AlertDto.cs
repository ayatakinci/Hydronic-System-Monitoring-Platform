using Hydronic.Contracts;

namespace Alerting.Api.Contracts;

public sealed record AlertDto(
    Guid Id,
    string DeviceId,
    string Zone,
    AlertType Type,
    AlertSeverity Severity,
    double TriggeringValue,
    string Message,
    DateTimeOffset RaisedAtUtc,
    DateTimeOffset? ResolvedAtUtc,
    bool IsActive);

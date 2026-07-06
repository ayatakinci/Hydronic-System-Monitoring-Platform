namespace Hydronic.Contracts;

public enum AlertType
{
    HighTemperature,
    LowTemperature,
    LowFlow,
}

public enum AlertSeverity
{
    Warning,
    Critical,
}

/// <summary>
/// Published by Alerting whenever a threshold rule fires. Not currently consumed by
/// another service, but kept as an event (rather than only a REST resource) so a future
/// notification service could subscribe without changing Alerting.
/// </summary>
public sealed record AlertRaised(
    Guid AlertId,
    string DeviceId,
    string Zone,
    AlertType Type,
    AlertSeverity Severity,
    double TriggeringValue,
    string Message,
    DateTimeOffset RaisedAtUtc);

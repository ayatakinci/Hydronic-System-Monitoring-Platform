using Hydronic.Contracts;

namespace Alerting.Api.Data;

public class Alert
{
    public Guid Id { get; set; }
    public string DeviceId { get; set; } = default!;
    public string Zone { get; set; } = default!;
    public AlertType Type { get; set; }
    public AlertSeverity Severity { get; set; }
    public double TriggeringValue { get; set; }
    public string Message { get; set; } = default!;
    public DateTimeOffset RaisedAtUtc { get; set; }
    public DateTimeOffset? ResolvedAtUtc { get; set; }
    public bool IsActive { get; set; } = true;
}

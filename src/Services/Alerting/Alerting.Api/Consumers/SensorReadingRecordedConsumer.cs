using Alerting.Api.Data;
using Alerting.Api.Rules;
using Hydronic.Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Alerting.Api.Consumers;

/// <summary>
/// Consumes every reading and maintains alert lifecycle state: resolves active alerts
/// whose condition no longer holds, and raises new ones for newly-triggered conditions.
/// Avoids re-raising an alert on every single reading while a condition persists.
/// </summary>
public class SensorReadingRecordedConsumer(AlertingDbContext db, IPublishEndpoint publishEndpoint)
    : IConsumer<SensorReadingRecorded>
{
    public async Task Consume(ConsumeContext<SensorReadingRecorded> context)
    {
        var reading = context.Message;
        var triggeredRules = AlertRuleEvaluator.Evaluate(reading.TemperatureCelsius, reading.FlowRateLitersPerMinute);
        var triggeredTypes = triggeredRules.Select(r => r.Type).ToHashSet();

        var activeAlerts = await db.Alerts
            .Where(a => a.DeviceId == reading.DeviceId && a.IsActive)
            .ToListAsync(context.CancellationToken);

        foreach (var active in activeAlerts.Where(a => !triggeredTypes.Contains(a.Type)))
        {
            active.IsActive = false;
            active.ResolvedAtUtc = DateTimeOffset.UtcNow;
        }

        var activeTypes = activeAlerts.Select(a => a.Type).ToHashSet();
        foreach (var rule in triggeredRules.Where(r => !activeTypes.Contains(r.Type)))
        {
            var alert = new Alert
            {
                Id = Guid.NewGuid(),
                DeviceId = reading.DeviceId,
                Zone = reading.Zone,
                Type = rule.Type,
                Severity = rule.Severity,
                TriggeringValue = rule.Value,
                Message = rule.Message,
                RaisedAtUtc = DateTimeOffset.UtcNow,
                IsActive = true,
            };
            db.Alerts.Add(alert);

            await publishEndpoint.Publish(
                new AlertRaised(alert.Id, alert.DeviceId, alert.Zone, alert.Type, alert.Severity,
                    alert.TriggeringValue, alert.Message, alert.RaisedAtUtc),
                context.CancellationToken);
        }

        await db.SaveChangesAsync(context.CancellationToken);
    }
}

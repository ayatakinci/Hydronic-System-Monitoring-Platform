using Hydronic.Contracts;

namespace Alerting.Api.Rules;

public sealed record TriggeredRule(AlertType Type, AlertSeverity Severity, double Value, string Message);

/// <summary>
/// Pure threshold-rule logic, deliberately kept free of EF Core/MassTransit so it can be
/// unit tested without any infrastructure.
/// </summary>
public static class AlertRuleEvaluator
{
    public const double HighTemperatureWarningC = 85;
    public const double HighTemperatureCriticalC = 95;
    public const double LowTemperatureWarningC = 10;
    public const double LowFlowWarningLpm = 5;
    public const double LowFlowCriticalLpm = 1;

    public static IReadOnlyList<TriggeredRule> Evaluate(double temperatureCelsius, double flowRateLitersPerMinute)
    {
        var triggered = new List<TriggeredRule>();

        if (temperatureCelsius >= HighTemperatureCriticalC)
        {
            triggered.Add(new TriggeredRule(AlertType.HighTemperature, AlertSeverity.Critical, temperatureCelsius,
                $"Temperature {temperatureCelsius:0.0}°C is at or above the critical threshold of {HighTemperatureCriticalC}°C."));
        }
        else if (temperatureCelsius >= HighTemperatureWarningC)
        {
            triggered.Add(new TriggeredRule(AlertType.HighTemperature, AlertSeverity.Warning, temperatureCelsius,
                $"Temperature {temperatureCelsius:0.0}°C is at or above the warning threshold of {HighTemperatureWarningC}°C."));
        }
        else if (temperatureCelsius <= LowTemperatureWarningC)
        {
            triggered.Add(new TriggeredRule(AlertType.LowTemperature, AlertSeverity.Warning, temperatureCelsius,
                $"Temperature {temperatureCelsius:0.0}°C is at or below the freeze-risk threshold of {LowTemperatureWarningC}°C."));
        }

        if (flowRateLitersPerMinute <= LowFlowCriticalLpm)
        {
            triggered.Add(new TriggeredRule(AlertType.LowFlow, AlertSeverity.Critical, flowRateLitersPerMinute,
                $"Flow rate {flowRateLitersPerMinute:0.0} L/min is at or below the critical threshold of {LowFlowCriticalLpm} L/min."));
        }
        else if (flowRateLitersPerMinute <= LowFlowWarningLpm)
        {
            triggered.Add(new TriggeredRule(AlertType.LowFlow, AlertSeverity.Warning, flowRateLitersPerMinute,
                $"Flow rate {flowRateLitersPerMinute:0.0} L/min is at or below the warning threshold of {LowFlowWarningLpm} L/min."));
        }

        return triggered;
    }
}

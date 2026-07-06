namespace Ingestion.Api.Simulation;

public sealed class VirtualDevice
{
    public required string DeviceId { get; init; }
    public required string Zone { get; init; }
    public required double BaselineTemperatureCelsius { get; init; }
    public required double BaselineFlowRateLitersPerMinute { get; init; }

    public double TemperatureCelsius { get; set; }
    public double FlowRateLitersPerMinute { get; set; }

    public static VirtualDevice AtBaseline(string deviceId, string zone, double baselineTemperature, double baselineFlow) =>
        new()
        {
            DeviceId = deviceId,
            Zone = zone,
            BaselineTemperatureCelsius = baselineTemperature,
            BaselineFlowRateLitersPerMinute = baselineFlow,
            TemperatureCelsius = baselineTemperature,
            FlowRateLitersPerMinute = baselineFlow,
        };
}

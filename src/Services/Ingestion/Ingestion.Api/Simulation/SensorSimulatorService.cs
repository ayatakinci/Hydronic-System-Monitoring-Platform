using MassTransit;

namespace Ingestion.Api.Simulation;

/// <summary>
/// Generates readings for a handful of virtual hydronic devices on a timer and publishes
/// them exactly the same way a real device's ingested reading would be published — the
/// rest of the system can't tell simulated readings apart from real ones.
/// </summary>
public sealed class SensorSimulatorService(
    IPublishEndpoint publishEndpoint,
    ILogger<SensorSimulatorService> logger) : BackgroundService
{
    private static readonly TimeSpan TickInterval = TimeSpan.FromSeconds(5);
    private const double TemperatureMinC = 0;
    private const double TemperatureMaxC = 130;
    private const double FlowMinLpm = 0;
    private const double FlowMaxLpm = 40;

    private readonly Random _random = new();

    private readonly List<VirtualDevice> _devices =
    [
        VirtualDevice.AtBaseline("boiler-1", "Boiler Room", baselineTemperature: 75, baselineFlow: 25),
        VirtualDevice.AtBaseline("zone-a", "Living Room Loop", baselineTemperature: 45, baselineFlow: 12),
        VirtualDevice.AtBaseline("zone-b", "Bedroom Loop", baselineTemperature: 40, baselineFlow: 10),
    ];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            foreach (var device in _devices)
            {
                Drift(device);

                var reading = SensorReadingMapper.ToEvent(device, DateTimeOffset.UtcNow);
                await publishEndpoint.Publish(reading, stoppingToken);

                logger.LogInformation(
                    "Published simulated reading for {DeviceId}: {Temperature}C, {Flow} L/min",
                    reading.DeviceId, reading.TemperatureCelsius, reading.FlowRateLitersPerMinute);
            }

            await Task.Delay(TickInterval, stoppingToken);
        }
    }

    private void Drift(VirtualDevice device)
    {
        var temperatureDelta = (_random.NextDouble() - 0.5) * 2;
        if (_random.NextDouble() < 0.05)
            temperatureDelta += _random.NextDouble() * 30; // occasional spike so alerts actually fire during a demo

        var flowDelta = (_random.NextDouble() - 0.5) * 1;
        if (_random.NextDouble() < 0.05)
            flowDelta -= _random.NextDouble() * 8; // occasional drop, e.g. simulating a pump hiccup

        device.TemperatureCelsius = SensorDriftCalculator.NextValue(
            device.TemperatureCelsius, device.BaselineTemperatureCelsius, temperatureDelta, TemperatureMinC, TemperatureMaxC);

        device.FlowRateLitersPerMinute = SensorDriftCalculator.NextValue(
            device.FlowRateLitersPerMinute, device.BaselineFlowRateLitersPerMinute, flowDelta, FlowMinLpm, FlowMaxLpm);
    }
}

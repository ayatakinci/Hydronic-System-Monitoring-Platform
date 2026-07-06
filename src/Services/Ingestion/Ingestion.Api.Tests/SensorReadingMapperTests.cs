using FluentAssertions;
using Ingestion.Api.Simulation;
using Xunit;

namespace Ingestion.Api.Tests;

public class SensorReadingMapperTests
{
    [Fact]
    public void ToEvent_MapsDeviceFieldsAndTimestamp()
    {
        var device = VirtualDevice.AtBaseline("boiler-1", "Boiler Room", baselineTemperature: 75, baselineFlow: 25);
        var timestamp = new DateTimeOffset(2026, 7, 6, 12, 0, 0, TimeSpan.Zero);

        var evt = SensorReadingMapper.ToEvent(device, timestamp);

        evt.DeviceId.Should().Be("boiler-1");
        evt.Zone.Should().Be("Boiler Room");
        evt.TemperatureCelsius.Should().Be(75);
        evt.FlowRateLitersPerMinute.Should().Be(25);
        evt.RecordedAtUtc.Should().Be(timestamp);
        evt.ReadingId.Should().NotBeEmpty();
    }

    [Fact]
    public void ToEvent_RoundsTemperatureAndFlowToExpectedPrecision()
    {
        var device = VirtualDevice.AtBaseline("zone-a", "Living Room Loop", baselineTemperature: 45, baselineFlow: 12);
        device.TemperatureCelsius = 45.1234;
        device.FlowRateLitersPerMinute = 12.5678;

        var evt = SensorReadingMapper.ToEvent(device, DateTimeOffset.UtcNow);

        evt.TemperatureCelsius.Should().Be(45.1);
        evt.FlowRateLitersPerMinute.Should().Be(12.57);
    }

    [Fact]
    public void ToEvent_GeneratesUniqueReadingIdsAcrossCalls()
    {
        var device = VirtualDevice.AtBaseline("zone-b", "Bedroom Loop", baselineTemperature: 40, baselineFlow: 10);

        var first = SensorReadingMapper.ToEvent(device, DateTimeOffset.UtcNow);
        var second = SensorReadingMapper.ToEvent(device, DateTimeOffset.UtcNow);

        first.ReadingId.Should().NotBe(second.ReadingId);
    }
}

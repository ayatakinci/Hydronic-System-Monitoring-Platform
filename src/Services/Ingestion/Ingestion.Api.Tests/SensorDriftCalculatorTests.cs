using FluentAssertions;
using Ingestion.Api.Simulation;
using Xunit;

namespace Ingestion.Api.Tests;

public class SensorDriftCalculatorTests
{
    [Fact]
    public void NextValue_WithHugePositiveDelta_ClampsToMax()
    {
        var result = SensorDriftCalculator.NextValue(current: 75, baseline: 75, delta: 10_000, min: 0, max: 130);

        result.Should().Be(130);
    }

    [Fact]
    public void NextValue_WithHugeNegativeDelta_ClampsToMin()
    {
        var result = SensorDriftCalculator.NextValue(current: 25, baseline: 25, delta: -10_000, min: 0, max: 40);

        result.Should().Be(0);
    }

    [Fact]
    public void NextValue_WithNoDelta_RevertsPartwayTowardBaseline()
    {
        var result = SensorDriftCalculator.NextValue(current: 100, baseline: 75, delta: 0, min: 0, max: 130);

        // 10% reversion factor: 100 + (75 - 100) * 0.1 = 97.5
        result.Should().BeApproximately(97.5, precision: 0.0001);
    }

    [Fact]
    public void NextValue_AtBaselineWithNoDelta_StaysAtBaseline()
    {
        var result = SensorDriftCalculator.NextValue(current: 45, baseline: 45, delta: 0, min: 0, max: 130);

        result.Should().Be(45);
    }

    [Fact]
    public void NextValue_StaysWithinBoundsAcrossManyRandomDeltas()
    {
        var random = new Random(42);
        double value = 75;

        for (var i = 0; i < 1000; i++)
        {
            var delta = (random.NextDouble() - 0.5) * 40;
            value = SensorDriftCalculator.NextValue(value, baseline: 75, delta, min: 0, max: 130);
            value.Should().BeInRange(0, 130);
        }
    }
}

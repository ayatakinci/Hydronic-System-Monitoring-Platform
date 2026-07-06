namespace Ingestion.Api.Simulation;

/// <summary>
/// Pure math for the next simulated value: reverts a fraction of the way back toward the
/// device's baseline (so anomalies self-correct over subsequent ticks, exercising the
/// Alerting service's resolve path) plus an arbitrary delta, clamped to physically
/// plausible bounds. Kept free of <see cref="Random"/> so it's deterministically testable.
/// </summary>
public static class SensorDriftCalculator
{
    public const double ReversionFactor = 0.1;

    public static double NextValue(double current, double baseline, double delta, double min, double max)
    {
        var reverted = current + (baseline - current) * ReversionFactor + delta;
        return Math.Clamp(reverted, min, max);
    }
}

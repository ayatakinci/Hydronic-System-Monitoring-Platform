using Alerting.Api.Rules;
using FluentAssertions;
using Hydronic.Contracts;
using Xunit;

namespace Alerting.Api.Tests;

public class AlertRuleEvaluatorTests
{
    [Fact]
    public void Evaluate_WithNormalReadings_TriggersNoRules()
    {
        var result = AlertRuleEvaluator.Evaluate(temperatureCelsius: 55, flowRateLitersPerMinute: 20);

        result.Should().BeEmpty();
    }

    [Theory]
    [InlineData(85, AlertSeverity.Warning)]
    [InlineData(90, AlertSeverity.Warning)]
    [InlineData(95, AlertSeverity.Critical)]
    [InlineData(120, AlertSeverity.Critical)]
    public void Evaluate_WithHighTemperature_TriggersHighTemperatureAtExpectedSeverity(
        double temperature, AlertSeverity expectedSeverity)
    {
        var result = AlertRuleEvaluator.Evaluate(temperature, flowRateLitersPerMinute: 20);

        result.Should().ContainSingle(r => r.Type == AlertType.HighTemperature && r.Severity == expectedSeverity);
    }

    [Fact]
    public void Evaluate_WithLowTemperature_TriggersLowTemperatureWarning()
    {
        var result = AlertRuleEvaluator.Evaluate(temperatureCelsius: 5, flowRateLitersPerMinute: 20);

        result.Should().ContainSingle(r => r.Type == AlertType.LowTemperature && r.Severity == AlertSeverity.Warning);
    }

    [Theory]
    [InlineData(5, AlertSeverity.Warning)]
    [InlineData(2, AlertSeverity.Warning)]
    [InlineData(1, AlertSeverity.Critical)]
    [InlineData(0, AlertSeverity.Critical)]
    public void Evaluate_WithLowFlow_TriggersLowFlowAtExpectedSeverity(double flowRate, AlertSeverity expectedSeverity)
    {
        var result = AlertRuleEvaluator.Evaluate(temperatureCelsius: 55, flowRate);

        result.Should().ContainSingle(r => r.Type == AlertType.LowFlow && r.Severity == expectedSeverity);
    }

    [Fact]
    public void Evaluate_WithHighTemperatureAndLowFlow_TriggersBothRulesIndependently()
    {
        var result = AlertRuleEvaluator.Evaluate(temperatureCelsius: 100, flowRateLitersPerMinute: 0.5);

        result.Should().HaveCount(2);
        result.Should().Contain(r => r.Type == AlertType.HighTemperature && r.Severity == AlertSeverity.Critical);
        result.Should().Contain(r => r.Type == AlertType.LowFlow && r.Severity == AlertSeverity.Critical);
    }

    [Theory]
    [InlineData(84.9)]
    [InlineData(10.1)]
    public void Evaluate_JustOutsideThresholds_TriggersNoTemperatureRule(double temperature)
    {
        var result = AlertRuleEvaluator.Evaluate(temperature, flowRateLitersPerMinute: 20);

        result.Should().NotContain(r => r.Type == AlertType.HighTemperature || r.Type == AlertType.LowTemperature);
    }
}

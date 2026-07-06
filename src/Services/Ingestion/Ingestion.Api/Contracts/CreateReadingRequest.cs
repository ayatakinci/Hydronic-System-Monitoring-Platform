namespace Ingestion.Api.Contracts;

/// <summary>Payload for a manual/device-pushed reading via <c>POST /api/readings</c>.</summary>
public sealed record CreateReadingRequest(
    string DeviceId,
    string Zone,
    double TemperatureCelsius,
    double FlowRateLitersPerMinute);

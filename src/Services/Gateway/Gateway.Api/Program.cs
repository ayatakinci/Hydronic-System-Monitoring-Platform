using Gateway.Api.Contracts;

var builder = WebApplication.CreateBuilder(args);

var frontendOrigin = builder.Configuration["Frontend:Origin"] ?? "http://localhost:3000";
builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
        policy.WithOrigins(frontendOrigin).AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddHttpClient("telemetry", client =>
    client.BaseAddress = new Uri(builder.Configuration["Services:TelemetryBaseUrl"] ?? "http://localhost:5082"));

builder.Services.AddHttpClient("alerting", client =>
    client.BaseAddress = new Uri(builder.Configuration["Services:AlertingBaseUrl"] ?? "http://localhost:5083"));

var app = builder.Build();

app.UseCors("frontend");

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

// The one endpoint that's actually Gateway's own logic rather than a passthrough route:
// it composes two independent services into a single response so the frontend doesn't
// need to know Telemetry and Alerting exist as separate services at all.
app.MapGet("/api/dashboard/summary", async (IHttpClientFactory httpClientFactory) =>
{
    var telemetryClient = httpClientFactory.CreateClient("telemetry");
    var alertingClient = httpClientFactory.CreateClient("alerting");

    var readingsTask = telemetryClient.GetFromJsonAsync<List<ReadingSummaryDto>>("/api/readings/latest");
    var alertsTask = alertingClient.GetFromJsonAsync<List<AlertSummaryDto>>("/api/alerts");

    await Task.WhenAll(readingsTask, alertsTask);

    var summary = new DashboardSummaryDto(
        await readingsTask ?? [],
        await alertsTask ?? []);

    return Results.Ok(summary);
});

app.MapReverseProxy();

app.Run();

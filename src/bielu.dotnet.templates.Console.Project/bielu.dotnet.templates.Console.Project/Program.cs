using bielu.dotnet.templates.Console.Project;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

var builder = Host.CreateApplicationBuilder(args);

// TODO: Uncomment after fixing ServiceDefaults reference
// builder.AddServiceDefaults();

// OpenTelemetry setup (standalone, use ServiceDefaults when available)
builder.Logging.AddOpenTelemetry(logging =>
{
    logging.IncludeFormattedMessage = true;
    logging.IncludeScopes = true;
});

builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics =>
    {
        metrics.AddHttpClientInstrumentation()
            .AddRuntimeInstrumentation();
    })
    .WithTracing(tracing =>
    {
        tracing.AddHttpClientInstrumentation();
    });

var otlpEndpoint = builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"];
if (otlpEndpoint != null)
{
    builder.Services.AddOpenTelemetry()
        .UseOtlpExporter();
}

builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();

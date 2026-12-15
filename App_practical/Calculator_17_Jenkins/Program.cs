
using System.Diagnostics;
using System.Diagnostics.Metrics;
using OpenTelemetry.Metrics;

var meter = new Meter("Calculator.Metrics");

var requestCounter = meter.CreateCounter<long>(
    "calculator_requests");

var errorCounter = meter.CreateCounter<long>(
    "calculator_errors");

var requestDuration = meter.CreateHistogram<double>(
    "calculator_request_duration",
    unit: "s");

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddOpenTelemetry()
    .WithMetrics(meterProviderBuilder =>
    {
        meterProviderBuilder.AddPrometheusExporter();

        meterProviderBuilder.AddAspNetCoreInstrumentation();

        meterProviderBuilder.AddMeter(
                    "Calculator.Metrics",
            "Microsoft.AspNetCore.Hosting",
            "Microsoft.AspNetCore.Server.Kestrel",
            "Microsoft.AspNetCore.Http.Connections");
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Calculator/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

app.Use(async (context, next) =>
{
    if (context.Request.Path == "/metrics")
    {
        await next();
        return;
    }

    var stopwatch = Stopwatch.StartNew();

    try
    {
        await next();
    }
    catch
    {
        errorCounter.Add(1);
        throw;
    }
    finally
    {
        stopwatch.Stop();

        var tags = new TagList
        {
            { "method", context.Request.Method },
            { "status_code", context.Response.StatusCode }
        };

        requestCounter.Add(1, tags);
        requestDuration.Record(
            stopwatch.Elapsed.TotalSeconds, tags);

        if (context.Response.StatusCode >= 500)
        {
            errorCounter.Add(1, tags);
        }
    }
});

app.MapPrometheusScrapingEndpoint();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Calculator}/{action=Index}/{id?}");

app.Run();

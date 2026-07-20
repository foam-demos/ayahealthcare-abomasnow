using Foam;
using OpenTelemetry.Instrumentation.AspNetCore;
using OpenTelemetry.Instrumentation.Http;

var builder = WebApplication.CreateBuilder(args);

// Initialize Foam instrumentation
Foam.Init(new FoamOptions
{
    ServiceName = "lotusone-vms-api",
    IsProduction = builder.Environment.IsProduction(),
    ApiKey = builder.Configuration["Foam:ApiKey"],
    AdditionalInstrumentations = new[]
    {
        new AspNetCoreInstrumentation(),
        new HttpClientInstrumentation()
    }
});

var app = builder.Build();
app.Run();
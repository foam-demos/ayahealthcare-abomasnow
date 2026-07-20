using Foam;
using OpenTelemetry.Instrumentation.AspNetCore;
using OpenTelemetry.Instrumentation.Http;

var builder = WebApplication.CreateBuilder(args);

Foam.Init(new FoamOptions
{
    ServiceName = "shifts-mobile-api",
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
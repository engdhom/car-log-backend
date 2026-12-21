using CarLog.Admin.Api.Extensions;
using CarLog.Api.Shared.Extensions;
using CarLog.Application;
using CarLog.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Logging
builder.AddSerilogLogging();

// Layers
builder.Services
    .AddApplication(builder.Configuration)
    .AddInfrastructure(builder.Configuration)
    .AddGlobalExceptionHandling()
    .AddJsonDefaults()
    .AddHealthEndpoint()
    .AddCurrentUser();

var app = builder.Build();

// Pipeline + routes
app.UseGlobalExceptionHandling();
app.UseRequestLogging();
app.MapApiEndpoints();

app.Run();

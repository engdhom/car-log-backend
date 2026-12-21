using CarLog.Api.Shared.Extensions;
using CarLog.Application;
using CarLog.Client.Api.Extensions;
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
    .AddCurrentUser()
    .AddJwtAuthentication(builder.Configuration)
    .AddAccountRateLimiting();

var app = builder.Build();

// Pipeline + routes
app.UseGlobalExceptionHandling();
app.UseRequestLogging();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapApiEndpoints();

app.Run();

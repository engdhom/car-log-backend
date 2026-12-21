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
    .AddTrustedForwardedHeaders(builder.Configuration)
    .AddAccountRateLimiting(builder.Configuration);

var app = builder.Build();

// Pipeline + routes; forwarded headers first so the limiter and the logs see the real address,
// and request logging outside the exception handler so it logs the final status
app.UseForwardedHeaders();
app.UseRequestLogging();
app.UseGlobalExceptionHandling();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapApiEndpoints();

app.Run();

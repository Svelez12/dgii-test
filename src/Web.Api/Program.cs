using System.Reflection;
using Application;
using HealthChecks.UI.Client;
using Infrastructure.Fiscal;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Web.Api;
using Web.Api.Extensions;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
if (OperatingSystem.IsWindows() && builder.Environment.IsDevelopment())
{
    string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(local, "DGII", "Web.Api", "Keys")))
        .ProtectKeysWithDpapi();
}

builder.Services.AddPresentation();
builder.Services.AddApplication();
builder.Services.AddPersistenciaFiscal(builder.Configuration);
builder.Services.AddUsuariosAuth(builder.Configuration);
builder.Services.AddJwtAuth(builder.Configuration);
builder.Services.AddRateLimitingInternal(builder.Configuration);
builder.Services.AddHybridCache();

string healthPort = Environment.GetEnvironmentVariable("PORT") ?? string.Empty;
string healthEndpoint = !string.IsNullOrWhiteSpace(healthPort)
    ? $"http://127.0.0.1:{healthPort}/health"
    : "/health";

builder.Services.AddHealthChecksUI(settings =>
{
    settings.SetEvaluationTimeInSeconds(30);
    settings.MaximumHistoryEntriesPerEndpoint(60);
    settings.AddHealthCheckEndpoint("DGII API", healthEndpoint);
}).AddInMemoryStorage();

builder.Services.AddEndpoints(Assembly.GetExecutingAssembly());

WebApplication app = builder.Build();
if (app.Configuration.GetValue<bool>("Fiscal:Inicializar"))
{
    await app.Services.GetRequiredService<InicializadorFiscal>()
        .AplicarAsync(app.Configuration.GetValue<bool>("Fiscal:Demo"), app.Lifetime.ApplicationStopping);
    await app.Services.InicializarUsuariosAsync(app.Configuration, app.Lifetime.ApplicationStopping);
}
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    await next();
});
app.UseExceptionHandler();
app.MapDefaultEndpoints();
app.Use(async (context, next) =>
{
    if (HttpMethods.IsGet(context.Request.Method) &&
        context.Request.Path.Equals("/health", StringComparison.OrdinalIgnoreCase) &&
        context.Request.Headers.Accept.ToString().Contains("text/html", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.Redirect("/health-ui", permanent: false);
        return;
    }

    await next();
});
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});
app.MapHealthChecksUI(options =>
{
    options.UIPath = "/health-ui";
    options.ApiPath = "/health-ui-api";
});
app.UseDefaultFiles();
app.UseStaticFiles();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapEndpoints(app.MapGroup("/api").RequireAuthorization());

await app.RunAsync();

namespace Web.Api
{
    public partial class Program;
}


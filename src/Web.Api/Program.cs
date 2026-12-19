using System.Reflection;
using Application;
using Web.Api.Extensions;
using Infrastructure.Fiscal;
using Microsoft.AspNetCore.DataProtection;
using Web.Api;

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


using Aspire.Hosting.Dotnet;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

if (OperatingSystem.IsWindows() && string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DCP_STATE_STORE_PATH")))
{
    string localData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    DirectoryInfo root = Directory.CreateDirectory(Path.Combine(localData, "DGII"));
    Environment.SetEnvironmentVariable("DCP_STATE_STORE_PATH", Path.Combine(root.FullName, "Dcp", "state.sqlite3"));
}

IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

if (OperatingSystem.IsWindows() && builder.Environment.IsDevelopment())
{
    string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(local, "DGII", "AppHost", "Keys")))
        .ProtectKeysWithDpapi();
}

IResourceBuilder<DotnetProjectResource> api = builder.AddDotnetProject("web-api", "../Web.Api/Web.Api.csproj")
    .WithHttpHealthCheck("/alive");

if (string.IsNullOrWhiteSpace(builder.Configuration["ConnectionStrings:Database"]))
{
    IResourceBuilder<PostgresDatabaseResource> database = builder
        .AddPostgres("postgres")
        .WithImageTag("17")
        .WithDataVolume("dgii-postgres17")
        .AddDatabase("Database", "dgii");

    api.WithReference(database).WaitFor(database);
}
else
{
    api.WithReference(builder.AddConnectionString("Database"));
}

builder.AddViteApp("frontend", "../../frontend")
    .WithEndpoint("http", endpoint => endpoint.Port = 5173)
    .WithEnvironment("API_URL", api.GetEndpoint("http"))
    .WaitFor(api)
    .WithHttpHealthCheck("/");

builder.Build().Run();

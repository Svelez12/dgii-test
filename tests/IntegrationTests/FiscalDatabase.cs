namespace IntegrationTests;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using Testcontainers.PostgreSql;
using Web.Api;

public sealed class FiscalDatabase : IAsyncLifetime
{
    private PostgreSqlContainer? container;
    private DbContext? temporaryDatabase;
    private string connection = string.Empty;

    public async Task InitializeAsync()
    {
        string? server = new ConfigurationBuilder().AddUserSecrets<FiscalDatabase>(optional: true)
            .AddEnvironmentVariables().Build().GetConnectionString("FiscalTests");
        if (string.IsNullOrWhiteSpace(server))
        {
            container = new PostgreSqlBuilder("postgres:17").Build();
            await container.StartAsync();
            connection = container.GetConnectionString();
            return;
        }

        var settings = new NpgsqlConnectionStringBuilder(server)
        {
            Database = $"dgii_test_{Guid.NewGuid():N}",
            Pooling = false
        };
        connection = settings.ConnectionString;
        var db = new DbContext(new DbContextOptionsBuilder().UseNpgsql(connection).Options);
        await db.Database.EnsureCreatedAsync();
        temporaryDatabase = db;
    }

    public WebApplicationFactory<Program> Create(string mode) =>
        new FiscalFactory(connection, mode);

    public async Task DisposeAsync()
    {
        if (temporaryDatabase is not null)
        {
            await temporaryDatabase.Database.EnsureDeletedAsync();
            await temporaryDatabase.DisposeAsync();
        }

        if (container is not null)
        {
            await container.DisposeAsync();
        }
    }
}


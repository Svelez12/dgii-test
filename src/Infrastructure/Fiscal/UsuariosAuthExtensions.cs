namespace Infrastructure.Fiscal;

using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Domain.Users;
using Infrastructure.Authentication;
using Infrastructure.Database;
using Infrastructure.DomainEvents;
using Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using SharedKernel;

public static class UsuariosAuthExtensions
{
    public static IServiceCollection AddUsuariosAuth(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("Database");

        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, UserContext>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddTransient<IDomainEventsDispatcher, DomainEventsDispatcher>();
        services.AddSingleton<ITokenProvider, TokenProvider>();

        services.AddDbContext<ApplicationDbContext>((provider, options) =>
            options.UseNpgsql(
                provider.GetRequiredService<NpgsqlDataSource>(),
                npgsqlOptions => npgsqlOptions.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Default))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            services.AddHealthChecks().AddNpgSql(connectionString);
        }

        return services;
    }

    public static async Task InicializarUsuariosAsync(
        this IServiceProvider services,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        ApplicationDbContext db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync(cancellationToken);

        string seedEmail = configuration["Auth:Usuario"]?.Trim() ?? string.Empty;
        string seedHash = configuration["Auth:ClaveHash"] ?? string.Empty;
        string seedPlain = configuration["Auth:Clave"] ?? string.Empty;

        bool hasPassword = !string.IsNullOrWhiteSpace(seedHash) || !string.IsNullOrWhiteSpace(seedPlain);
        if (string.IsNullOrWhiteSpace(seedEmail) || !hasPassword)
        {
            return;
        }

        bool exists = await db.Users.AnyAsync(u => u.Email == seedEmail, cancellationToken);
        if (exists)
        {
            return;
        }

        IPasswordHasher hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        string passwordHash = !string.IsNullOrWhiteSpace(seedHash)
            ? seedHash
            : hasher.Hash(seedPlain);

        db.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Email = seedEmail,
            FirstName = "Administrador",
            LastName = "DGII",
            PasswordHash = passwordHash
        });

        await db.SaveChangesAsync(cancellationToken);
    }
}

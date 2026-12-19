
namespace Infrastructure.Fiscal;

using Application.Abstractions.Authentication;
using Application.Fiscal;
using Infrastructure.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;

public static class PersistenciaFiscal
{
    public static IServiceCollection AddPersistenciaFiscal(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(provider =>
        {
            string? cadena = configuration.GetConnectionString("Database");
            if (string.IsNullOrWhiteSpace(cadena))
            {
                throw new InvalidOperationException("Falta ConnectionStrings:Database para PostgreSQL.");
            }

            return new NpgsqlDataSourceBuilder(cadena)
                .UseLoggerFactory(provider.GetRequiredService<ILoggerFactory>()).Build();
        });
        services.AddDbContext<FiscalDbContext>((provider, options) =>
            options.UseNpgsql(provider.GetRequiredService<NpgsqlDataSource>()).UseSnakeCaseNamingConvention());
        services.AddScoped<RegistroEf>();
        services.AddScoped<RegistroProcedimientos>();
        services.AddScoped<IRegistroFiscal>(provider => configuration["Fiscal:Modo"] switch
        {
            "EntityFramework" => provider.GetRequiredService<RegistroEf>(),
            "Procedimientos" or null => provider.GetRequiredService<RegistroProcedimientos>(),
            _ => throw new InvalidOperationException("Fiscal:Modo debe ser Procedimientos o EntityFramework.")
        });
        services.AddSingleton<InicializadorFiscal>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        return services;
    }
}

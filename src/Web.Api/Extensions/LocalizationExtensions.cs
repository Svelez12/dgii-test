
namespace Web.Api.Extensions;

using Microsoft.AspNetCore.Localization;

internal static class LocalizationExtensions
{
    internal static IServiceCollection AddRequestLanguages(this IServiceCollection services, IConfiguration configuration)
    {
        string defaultCulture = configuration["Localization:DefaultCulture"] ?? "es";
        string[] supportedCultures = configuration.GetSection("Localization:SupportedCultures").Get<string[]>() ?? ["es", "en"];

        if (!supportedCultures.Contains(defaultCulture, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Localization:DefaultCulture must be included in Localization:SupportedCultures.");
        }

        services.Configure<RequestLocalizationOptions>(options =>
        {
            options.SetDefaultCulture(defaultCulture)
                .AddSupportedCultures(supportedCultures)
                .AddSupportedUICultures(supportedCultures);
            options.ApplyCurrentCultureToResponseHeaders = true;
            options.RequestCultureProviders = [new AcceptLanguageHeaderRequestCultureProvider()];
        });

        return services;
    }
}

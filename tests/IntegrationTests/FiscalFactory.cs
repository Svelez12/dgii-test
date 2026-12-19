namespace IntegrationTests;

using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Web.Api;

internal sealed class FiscalFactory(string connection, string mode) : WebApplicationFactory<Program>
{
    internal const string TestUser = "test-admin";
    internal const string TestPassword = "test-password-2026";
    private const string TestSecret = "integration-tests-jwt-secret-key-at-least-32-chars!";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Database", connection);
        builder.UseSetting("Fiscal:Inicializar", "true");
        builder.UseSetting("Fiscal:Demo", "true");
        builder.UseSetting("Fiscal:Modo", mode);
        builder.UseSetting("Jwt:Secret", TestSecret);
        builder.UseSetting("Jwt:Issuer", "integration-tests");
        builder.UseSetting("Jwt:Audience", "integration-tests");
        builder.UseSetting("Jwt:ExpirationInMinutes", "60");
        builder.UseSetting("Auth:Usuario", TestUser);
        builder.UseSetting("Auth:Clave", TestPassword);
    }

    internal static async Task<HttpClient> CreateAuthenticatedClientAsync(WebApplicationFactory<Program> factory)
    {
        HttpClient client = factory.CreateClient();
        using HttpResponseMessage response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { email = TestUser, password = TestPassword });
        response.EnsureSuccessStatusCode();
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        string token = body.GetProperty("token").GetString()!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }
}

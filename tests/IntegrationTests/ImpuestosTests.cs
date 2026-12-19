namespace IntegrationTests;

using Microsoft.AspNetCore.Mvc.Testing;
using Web.Api;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

public sealed class ImpuestosTests : IClassFixture<FiscalDatabase>
{
    private readonly FiscalDatabase database;

    public ImpuestosTests(FiscalDatabase database)
    {
        this.database = database;
    }

    [Fact]
    public async Task CambioDeTasa_RespetaVigenciaEHistoricoEnAmbosModos()
    {
        await using WebApplicationFactory<Program> factory = database.Create("Procedimientos");
        NpgsqlDataSource origen = factory.Services.GetRequiredService<NpgsqlDataSource>();
        await using NpgsqlCommand setup = origen.CreateCommand("""
            CALL fiscal.guardar_contribuyente('000000001', 'PRUEBA', 'J', 'A', 'RNC');
            CALL fiscal.registrar_comprobante('000000001', 'A', DATE '2030-01-01', 100);
            CALL fiscal.programar_impuesto('ITBIS', DATE '2030-01-01', 16.5);
            CALL fiscal.registrar_comprobante('000000001', 'B', DATE '2029-12-31', 100);
            CALL fiscal.registrar_comprobante('000000001', 'C', DATE '2030-01-01', 100);
            """);
        await setup.ExecuteNonQueryAsync();

        foreach (string modo in new[] { "Procedimientos", "EntityFramework" })
        {
            await using WebApplicationFactory<Program> app = database.Create(modo);
            using HttpClient client = await FiscalFactory.CreateAuthenticatedClientAsync(app);
            JsonElement detalle = await client.GetFromJsonAsync<JsonElement>("/api/contribuyentes/000000001/comprobantes");
            detalle.GetProperty("totalItbis").GetDecimal().ShouldBe(52.50m);
            JsonElement filas = detalle.GetProperty("comprobantes");
            filas[0].GetProperty("tasaItbis").GetDecimal().ShouldBe(18m);
            filas[1].GetProperty("tasaItbis").GetDecimal().ShouldBe(18m);
            filas[2].GetProperty("tasaItbis").GetDecimal().ShouldBe(16.5m);
            filas[2].TryGetProperty("itbis18", out _).ShouldBeFalse();
        }
    }
}


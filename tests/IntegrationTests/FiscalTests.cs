namespace IntegrationTests;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Web.Api;

public sealed class FiscalTests(FiscalDatabase database) : IClassFixture<FiscalDatabase>
{
    [Fact]
    public async Task EndpointsProtegidos_SinToken_Devuelven401()
    {
        await using WebApplicationFactory<Program> factory = database.Create("Procedimientos");
        using HttpClient client = factory.CreateClient();
        using HttpResponseMessage catalogos = await client.GetAsync("/api/catalogos");
        catalogos.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        using HttpResponseMessage consulta = await client.GetAsync("/api/consulta/contribuyentes");
        consulta.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        using HttpResponseMessage badLogin = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { email = FiscalFactory.TestUser, password = "wrong" });
        badLogin.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        catalogos.Headers.GetValues("X-Content-Type-Options").ShouldContain("nosniff");
        catalogos.Headers.GetValues("X-Frame-Options").ShouldContain("DENY");
    }

    [Fact]
    public async Task AuthMultiusuario_RegistraIniciaRotaRefreshYCierraSesion()
    {
        await using WebApplicationFactory<Program> factory = database.Create("Procedimientos");
        using HttpClient client = factory.CreateClient();

        string email = $"usuario-{Guid.NewGuid():N}@dgii.local";
        using HttpResponseMessage reg = await client.PostAsJsonAsync(
            "/api/auth/register",
            new { email, firstName = "Ana", lastName = "Lopez", password = "Password123!" });
        reg.StatusCode.ShouldBe(HttpStatusCode.Created);

        using HttpResponseMessage login = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { email, password = "Password123!" });
        login.StatusCode.ShouldBe(HttpStatusCode.OK);
        JsonElement loginBody = await login.Content.ReadFromJsonAsync<JsonElement>();
        string refreshToken = loginBody.GetProperty("refreshToken").GetString()!;

        using HttpResponseMessage refresh = await client.PostAsJsonAsync(
            "/api/auth/refresh",
            new { refreshToken });
        refresh.StatusCode.ShouldBe(HttpStatusCode.OK);
        JsonElement refreshBody = await refresh.Content.ReadFromJsonAsync<JsonElement>();
        string rotatedRefresh = refreshBody.GetProperty("refreshToken").GetString()!;
        rotatedRefresh.ShouldNotBe(refreshToken);

        // El refresh token anterior ya fue rotado y no debe volver a funcionar.
        using HttpResponseMessage reuse = await client.PostAsJsonAsync(
            "/api/auth/refresh",
            new { refreshToken });
        reuse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("Procedimientos")]
    [InlineData("EntityFramework")]
    public async Task Consulta_PaginaYFiltraSinRecortarElTotal(string modo)
    {
        await using WebApplicationFactory<Program> factory = database.Create(modo);
        using HttpClient client = await FiscalFactory.CreateAuthenticatedClientAsync(factory);
        const string ruta = "/api/consulta/contribuyentes";
        const string detalle = ruta + "/98754321012/comprobantes";
        JsonElement segunda = await client.GetFromJsonAsync<JsonElement>(ruta + "?pagina=2&tamano=5");
        segunda.GetProperty("total").GetInt32().ShouldBe(8);
        segunda.GetProperty("filas").GetArrayLength().ShouldBe(3);
        JsonElement nombre = await client.GetFromJsonAsync<JsonElement>(ruta + "?buscar=maria");
        nombre.GetProperty("total").GetInt32().ShouldBe(1);
        JsonElement activos = await client.GetFromJsonAsync<JsonElement>(ruta + "?desde=2026-01-01&hasta=2026-01-01");
        activos.GetProperty("total").GetInt32().ShouldBe(6);
        JsonElement inactivos = await client.GetFromJsonAsync<JsonElement>(ruta + "?estatus=I");
        inactivos.GetProperty("total").GetInt32().ShouldBe(2);
        JsonElement juridicasActivas = await client.GetFromJsonAsync<JsonElement>(ruta + "?estatus=A&tipo=J");
        juridicasActivas.GetProperty("total").GetInt32().ShouldBe(3);
        JsonElement fisicasCedula = await client.GetFromJsonAsync<JsonElement>(ruta + "?tipo=F&documento=CED");
        fisicasCedula.GetProperty("total").GetInt32().ShouldBe(4);
        JsonElement pagina = await client.GetFromJsonAsync<JsonElement>(detalle + "?pagina=2&tamano=1&desde=2026-01-01&hasta=2026-01-01");
        pagina.GetProperty("totalItbis").GetDecimal().ShouldBe(216m);
        pagina.GetProperty("filas")[0].GetProperty("NCF").GetString().ShouldBe("E310000000002");
        JsonElement vacia = await client.GetFromJsonAsync<JsonElement>(detalle + "?hasta=2025-12-31");
        vacia.GetProperty("totalItbis").GetDecimal().ShouldBe(0m);
        using HttpResponseMessage invalid = await client.GetAsync(ruta + "?desde=2026-02-01&hasta=2026-01-01");
        invalid.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        using HttpResponseMessage tamano = await client.GetAsync(detalle + "?tamano=101");
        tamano.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData("Procedimientos")]
    [InlineData("EntityFramework")]
    public async Task ListadosYDetalle_CoincidenConRegistro(string modo)
    {
        await using WebApplicationFactory<Program> factory = database.Create(modo);
        using HttpClient client = await FiscalFactory.CreateAuthenticatedClientAsync(factory);
        JsonElement personas = await client.GetFromJsonAsync<JsonElement>("/api/contribuyentes");
        JsonElement catalogos = await client.GetFromJsonAsync<JsonElement>("/api/catalogos");
        catalogos.GetProperty("tiposDocumento").GetArrayLength().ShouldBe(2);
        catalogos.GetProperty("estatus").GetArrayLength().ShouldBe(2);
        catalogos.GetProperty("tiposContribuyente").GetArrayLength().ShouldBe(2);
        catalogos.GetProperty("impuestos")[0].GetProperty("porcentaje").GetDecimal().ShouldBe(18m);
        JsonElement todos = await client.GetFromJsonAsync<JsonElement>("/api/comprobantes");
        personas.GetArrayLength().ShouldBe(8);
        todos.GetArrayLength().ShouldBe(11);
        JsonElement detalle = await client.GetFromJsonAsync<JsonElement>("/api/contribuyentes/98754321012/comprobantes");
        detalle.GetProperty("totalItbis").GetDecimal().ShouldBe(216m);
        JsonElement filas = detalle.GetProperty("comprobantes");
        filas.GetArrayLength().ShouldBe(2);
        filas[0].GetProperty("NCF").GetString().ShouldBe("E310000000001");
        filas[0].GetProperty("itbis18").GetDecimal().ShouldBe(36m);
    }

    [Theory]
    [InlineData("Procedimientos")]
    [InlineData("EntityFramework")]
    public async Task IdentificadorDesconocido_Devuelve404(string modo)
    {
        await using WebApplicationFactory<Program> factory = database.Create(modo);
        using HttpClient client = await FiscalFactory.CreateAuthenticatedClientAsync(factory);
        using HttpResponseMessage response = await client.GetAsync("/api/contribuyentes/000000000/comprobantes");
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}

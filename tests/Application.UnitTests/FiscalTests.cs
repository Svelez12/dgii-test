namespace Application.UnitTests;

using Application.Fiscal;
using Application.Fiscal.Catalogos.Get;
using Application.Fiscal.Comprobantes.Paginar;
using Application.Fiscal.Contribuyentes.GetComprobantes;
using Application.Fiscal.Contribuyentes.Paginar;
using Domain.Fiscal;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using SharedKernel;

public sealed class FiscalTests
{
    [Fact]
    public void Detalle_SumaTasasHistoricasRedondeandoCadaFactura()
    {
        var detalle = new Detalle(new("01", "A", "F", "activo", "RNC"),
            [new("01", "A", 0.25m, default, 18m), new("01", "B", 0.25m, default, 18m),
             new("01", "C", 100m, default, 16.5m)]);
        detalle.TotalItbis.ShouldBe(16.60m);
        detalle.Comprobantes[2].Itbis18.ShouldBeNull();
    }

    [Fact]
    public async Task Consulta_RechazaTransaccionDuplicada()
    {
        IRegistroFiscal fuente = Substitute.For<IRegistroFiscal>();
        fuente.ContribuyentesAsync("01", default).Returns(new Contribuyente[] { new("01", "A", "F", "activo", "RNC") });
        fuente.ComprobantesAsync("01", default).Returns(new Comprobante[]
        {
            new("01", "A", 1m, default, 18m), new("01", "A", 2m, default, 18m)
        });
        var handler = new GetContribuyenteComprobantesQueryHandler(
            fuente,
            NullLogger<GetContribuyenteComprobantesQueryHandler>.Instance);
        await Should.ThrowAsync<InvalidDataException>(() => handler.Handle(new GetContribuyenteComprobantesQuery("01"), default));
    }

    [Fact]
    public async Task Catalogos_UsaHybridCacheYConsultaUnaSolaVez()
    {
        IRegistroFiscal fuente = Substitute.For<IRegistroFiscal>();
        var catalogos = new CatalogosFiscales(
            [new("A", "activo")],
            [new("F", "PERSONA FISICA")],
            [new("CED", "Cédula", 11)],
            [new("ITBIS", new DateOnly(2000, 1, 1), 18m)]);
        fuente.CatalogosAsync(Arg.Any<CancellationToken>()).Returns(catalogos);

        var services = new ServiceCollection();
        services.AddHybridCache();
        using ServiceProvider provider = services.BuildServiceProvider();
        HybridCache cache = provider.GetRequiredService<HybridCache>();

        var handler = new GetCatalogosQueryHandler(fuente, cache);
        Result<CatalogosFiscales> primero = await handler.Handle(new GetCatalogosQuery(), default);
        Result<CatalogosFiscales> segundo = await handler.Handle(new GetCatalogosQuery(), default);

        primero.Value.Estatus.ShouldBe(catalogos.Estatus);
        primero.Value.TiposContribuyente.ShouldBe(catalogos.TiposContribuyente);
        primero.Value.TiposDocumento.ShouldBe(catalogos.TiposDocumento);
        primero.Value.Impuestos.ShouldBe(catalogos.Impuestos);
        segundo.Value.Estatus.ShouldBe(catalogos.Estatus);
        await fuente.Received(1).CatalogosAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PaginarContribuyentes_PropagaFiltrosDeCatalogo()
    {
        IRegistroFiscal fuente = Substitute.For<IRegistroFiscal>();
        var filtro = new FiltroFiscal(1, 5, null, null, "A", "F", "CED");
        var pagina = new PaginaFiscal<Contribuyente>([], 0);
        fuente.PaginarContribuyentesAsync("perez", filtro, default).Returns(pagina);

        var handler = new PaginarContribuyentesQueryHandler(fuente);
        Result<PaginaFiscal<Contribuyente>> result = await handler.Handle(
            new PaginarContribuyentesQuery("perez", filtro), default);

        result.Value.ShouldBe(pagina);
        await fuente.Received(1).PaginarContribuyentesAsync("perez", filtro, default);
    }

    [Fact]
    public async Task PaginarComprobantes_DevuelveNullSiNoExisteContribuyente()
    {
        IRegistroFiscal fuente = Substitute.For<IRegistroFiscal>();
        fuente.ContribuyentesAsync("999", default).Returns([]);

        var handler = new PaginarComprobantesQueryHandler(fuente);
        Result<PaginaFiscal<Comprobante>?> result = await handler.Handle(
            new PaginarComprobantesQuery("999", new FiltroFiscal()), default);

        result.Value.ShouldBeNull();
        await fuente.DidNotReceive().PaginarComprobantesAsync(
            Arg.Any<string>(), Arg.Any<FiltroFiscal>(), Arg.Any<CancellationToken>());
    }
}

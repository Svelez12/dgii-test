
namespace Web.Api.Endpoints.Comprobantes;

using Application.Abstractions.Messaging;
using Application.Fiscal;
using Application.Fiscal.Comprobantes.Paginar;
using Domain.Fiscal;
using SharedKernel;

internal sealed class Paginar : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/consulta/contribuyentes/{id}/comprobantes", async (
            string id,
            [AsParameters] FiltroFiscal filtro,
            IQueryHandler<PaginarComprobantesQuery, PaginaFiscal<Comprobante>?> handler,
            CancellationToken ct) =>
        {
            if (!filtro.EsValido)
            {
                return Results.BadRequest("Revisa la página, el tamaño y las fechas.");
            }

            Result<PaginaFiscal<Comprobante>?> result = await handler.Handle(
                new PaginarComprobantesQuery(id, filtro), ct);
            return result.Value is PaginaFiscal<Comprobante> pagina ? Results.Ok(pagina) : Results.NotFound();
        });
    }
}

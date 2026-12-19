
namespace Web.Api.Endpoints.Contribuyentes;

using Application.Abstractions.Messaging;
using Application.Fiscal;
using Application.Fiscal.Contribuyentes.Paginar;
using Domain.Fiscal;
using SharedKernel;

internal sealed class Paginar : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/consulta/contribuyentes", async (
            [AsParameters] FiltroFiscal filtro,
            string? buscar,
            IQueryHandler<PaginarContribuyentesQuery, PaginaFiscal<Contribuyente>> handler,
            CancellationToken ct) =>
        {
            if (!filtro.EsValido || buscar?.Length > 200)
            {
                return Results.BadRequest("Revisa la página, el tamaño, las fechas y la búsqueda.");
            }

            Result<PaginaFiscal<Contribuyente>> result = await handler.Handle(
                new PaginarContribuyentesQuery(buscar?.Trim() ?? string.Empty, filtro), ct);
            return Results.Ok(result.Value);
        });
    }
}

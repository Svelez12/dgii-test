
namespace Web.Api.Endpoints.Contribuyentes;

using Application.Abstractions.Messaging;
using Application.Fiscal;
using Application.Fiscal.Contribuyentes.GetComprobantes;
using SharedKernel;

internal sealed class GetComprobantes : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/contribuyentes/{id}/comprobantes", async (
            string id,
            IQueryHandler<GetContribuyenteComprobantesQuery, Detalle?> handler,
            CancellationToken ct) =>
        {
            Result<Detalle?> result = await handler.Handle(new GetContribuyenteComprobantesQuery(id), ct);
            return result.Value is Detalle detalle ? Results.Ok(detalle) : Results.NotFound();
        });
    }
}


namespace Web.Api.Endpoints.Comprobantes;

using Application.Abstractions.Messaging;
using Application.Fiscal.Comprobantes.Get;
using Domain.Fiscal;
using SharedKernel;

internal sealed class Get : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/comprobantes", async (
            IQueryHandler<GetComprobantesQuery, IReadOnlyList<Comprobante>> handler,
            CancellationToken ct) =>
        {
            Result<IReadOnlyList<Comprobante>> result = await handler.Handle(new GetComprobantesQuery(), ct);
            return Results.Ok(result.Value);
        })
        .WithSummary("Listar todos los comprobantes (sin paginación)")
        .WithDescription("Conservado por compatibilidad. Para grandes volúmenes usa GET /api/consulta/contribuyentes/{id}/comprobantes.");
    }
}

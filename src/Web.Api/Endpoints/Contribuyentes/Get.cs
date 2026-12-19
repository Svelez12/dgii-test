
namespace Web.Api.Endpoints.Contribuyentes;

using Application.Abstractions.Messaging;
using Application.Fiscal.Contribuyentes.Get;
using Domain.Fiscal;
using SharedKernel;

internal sealed class Get : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/contribuyentes", async (
            IQueryHandler<GetContribuyentesQuery, IReadOnlyList<Contribuyente>> handler,
            CancellationToken ct) =>
        {
            Result<IReadOnlyList<Contribuyente>> result = await handler.Handle(new GetContribuyentesQuery(), ct);
            return Results.Ok(result.Value);
        })
        .WithSummary("Listar todos los contribuyentes (sin paginación)")
        .WithDescription("Conservado por compatibilidad. Para grandes volúmenes usa GET /api/consulta/contribuyentes.");
    }
}

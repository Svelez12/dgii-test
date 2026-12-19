
namespace Web.Api.Endpoints.Catalogos;

using Application.Abstractions.Messaging;
using Application.Fiscal;
using Application.Fiscal.Catalogos.Get;
using SharedKernel;

internal sealed class Get : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/catalogos", async (
            IQueryHandler<GetCatalogosQuery, CatalogosFiscales> handler,
            CancellationToken ct) =>
        {
            Result<CatalogosFiscales> result = await handler.Handle(new GetCatalogosQuery(), ct);
            return Results.Ok(result.Value);
        });
    }
}

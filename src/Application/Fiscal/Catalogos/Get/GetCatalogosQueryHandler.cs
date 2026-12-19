namespace Application.Fiscal.Catalogos.Get;

using Application.Abstractions.Messaging;
using Microsoft.Extensions.Caching.Hybrid;
using SharedKernel;

internal sealed class GetCatalogosQueryHandler(IRegistroFiscal registro, HybridCache cache)
    : IQueryHandler<GetCatalogosQuery, CatalogosFiscales>
{
    private static readonly HybridCacheEntryOptions CacheOptions = new()
    {
        Expiration = TimeSpan.FromMinutes(10),
        LocalCacheExpiration = TimeSpan.FromMinutes(5)
    };

    public async Task<Result<CatalogosFiscales>> Handle(GetCatalogosQuery query, CancellationToken cancellationToken)
    {
        CatalogosFiscales catalogos = await cache.GetOrCreateAsync(
            FiscalCacheKeys.Catalogos,
            async ct => await registro.CatalogosAsync(ct),
            CacheOptions,
            cancellationToken: cancellationToken);

        return Result.Success(catalogos);
    }
}

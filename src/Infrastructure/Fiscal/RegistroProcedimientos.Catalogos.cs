
namespace Infrastructure.Fiscal;

using Application.Fiscal;
using Npgsql;

internal sealed partial class RegistroProcedimientos
{
    public async Task<CatalogosFiscales> CatalogosAsync(CancellationToken cancellationToken)
    {
        await using NpgsqlCommand comando = origen.CreateCommand("CALL fiscal.listar_catalogos(NULL)");
        return await LeerAsync<CatalogosFiscales>(comando, cancellationToken);
    }
}

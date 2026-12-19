
namespace Infrastructure.Fiscal;

using Application.Fiscal;
using Domain.Fiscal;
using Npgsql;
using NpgsqlTypes;

internal sealed partial class RegistroProcedimientos
{
    public async Task<PaginaFiscal<Contribuyente>> PaginarContribuyentesAsync(string buscar, FiltroFiscal filtro, CancellationToken cancellationToken)
    {
        await using NpgsqlCommand comando = origen.CreateCommand("CALL fiscal.paginar_contribuyentes($1,$2,$3,$4,$5,$6,$7,$8,NULL)");
        comando.Parameters.AddWithValue(buscar);
        comando.Parameters.AddWithValue(NpgsqlDbType.Date, filtro.Desde is DateOnly desde ? desde : DBNull.Value);
        comando.Parameters.AddWithValue(NpgsqlDbType.Date, filtro.Hasta is DateOnly hasta ? hasta : DBNull.Value);
        comando.Parameters.AddWithValue(filtro.Salto);
        comando.Parameters.AddWithValue(filtro.Tamano);
        comando.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)filtro.Estatus ?? DBNull.Value });
        comando.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)filtro.Tipo ?? DBNull.Value });
        comando.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)filtro.Documento ?? DBNull.Value });
        return await LeerAsync<PaginaFiscal<Contribuyente>>(comando, cancellationToken);
    }

    public Task<IReadOnlyList<Contribuyente>> ContribuyentesAsync(string? numero, CancellationToken cancellationToken) =>
        ConsultarAsync<Contribuyente>("CALL fiscal.listar_contribuyentes($1, NULL)", numero, cancellationToken);
}

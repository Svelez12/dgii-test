
namespace Infrastructure.Fiscal;

using System.Text.Json;
using Application.Fiscal;
using Npgsql;
using NpgsqlTypes;

internal sealed partial class RegistroProcedimientos(NpgsqlDataSource origen) : IRegistroFiscal
{
    private async Task<PaginaFiscal<T>> PaginarAsync<T>(string sql, string valor, FiltroFiscal filtro, CancellationToken cancellationToken)
    {
        await using NpgsqlCommand comando = origen.CreateCommand(sql);
        comando.Parameters.AddWithValue(valor);
        comando.Parameters.AddWithValue(NpgsqlDbType.Date, filtro.Desde is DateOnly desde ? desde : DBNull.Value);
        comando.Parameters.AddWithValue(NpgsqlDbType.Date, filtro.Hasta is DateOnly hasta ? hasta : DBNull.Value);
        comando.Parameters.AddWithValue(filtro.Salto);
        comando.Parameters.AddWithValue(filtro.Tamano);
        return await LeerAsync<PaginaFiscal<T>>(comando, cancellationToken);
    }

    private async Task<IReadOnlyList<T>> ConsultarAsync<T>(string sql, string? numero, CancellationToken cancellationToken)
    {
        await using NpgsqlCommand comando = origen.CreateCommand(sql);
        comando.Parameters.Add(new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Text, Value = (object?)numero ?? DBNull.Value });
        return await LeerAsync<T[]>(comando, cancellationToken);
    }

    private static async Task<T> LeerAsync<T>(NpgsqlCommand comando, CancellationToken cancellationToken)
    {
        object? resultado = await comando.ExecuteScalarAsync(cancellationToken);
        return resultado is string json && JsonSerializer.Deserialize<T>(json, JsonSerializerOptions.Web) is { } filas
            ? filas : throw new InvalidDataException("Respuesta inesperada del procedimiento fiscal.");
    }
}


namespace Infrastructure.Fiscal;

using Microsoft.Extensions.Logging;
using Npgsql;

public sealed partial class InicializadorFiscal(NpgsqlDataSource origen, ILogger<InicializadorFiscal> logger)
{
    public async Task AplicarAsync(bool demo, CancellationToken cancellationToken)
    {
        await using NpgsqlConnection conexion = await origen.OpenConnectionAsync(cancellationToken);
        await using NpgsqlTransaction transaccion = await conexion.BeginTransactionAsync(cancellationToken);
        try
        {
            await using var bloqueo = new NpgsqlCommand("""
                SELECT pg_advisory_xact_lock(85201437);
                CREATE TABLE IF NOT EXISTS public.dgii_migraciones (
                    archivo text PRIMARY KEY, aplicada timestamptz NOT NULL DEFAULT now()
                );
                """, conexion, transaccion);
            await bloqueo.ExecuteNonQueryAsync(cancellationToken);
            await EjecutarAsync(conexion, transaccion, "001_esquema.sql", cancellationToken);
            if (demo)
            {
                await EjecutarAsync(conexion, transaccion, "002_demo.sql", cancellationToken);
            }

            await EjecutarAsync(conexion, transaccion, "003_catalogos.sql", cancellationToken);
            await EjecutarAsync(conexion, transaccion, "004_paginacion.sql", cancellationToken);
            await EjecutarAsync(conexion, transaccion, "005_filtros_catalogos.sql", cancellationToken);
            await EjecutarAsync(conexion, transaccion, "006_indices_catalogos.sql", cancellationToken);
            await transaccion.CommitAsync(cancellationToken);
        }
        catch (NpgsqlException ex)
        {
            ErrorMigracion(ex);
            throw;
        }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Security", "CA2100",
        Justification = "El SQL proviene exclusivamente de recursos incrustados en el ensamblado, sin entradas externas.")]
    private static async Task EjecutarAsync(NpgsqlConnection conexion, NpgsqlTransaction transaccion,
        string archivo, CancellationToken cancellationToken)
    {
        await using var marca = new NpgsqlCommand(
            "INSERT INTO public.dgii_migraciones (archivo) VALUES ($1) ON CONFLICT DO NOTHING", conexion, transaccion);
        marca.Parameters.AddWithValue(archivo);
        if (await marca.ExecuteNonQueryAsync(cancellationToken) == 0)
        {
            return;
        }

        using Stream recurso = typeof(InicializadorFiscal).Assembly.GetManifestResourceStream(
            $"Infrastructure.Fiscal.Sql.{archivo}") ?? throw new FileNotFoundException(archivo);
        using var lector = new StreamReader(recurso);
        await using var comando = new NpgsqlCommand(await lector.ReadToEndAsync(cancellationToken), conexion, transaccion);
        await comando.ExecuteNonQueryAsync(cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Falló la inicialización del esquema fiscal de PostgreSQL.")]
    private partial void ErrorMigracion(Exception exception);
}

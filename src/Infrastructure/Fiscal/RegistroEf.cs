
namespace Infrastructure.Fiscal;

using System.Text.Json;
using Application.Fiscal;
using Domain.Fiscal;
using Microsoft.EntityFrameworkCore;

internal sealed class RegistroEf(FiscalDbContext db) : IRegistroFiscal
{
    public Task<PaginaFiscal<Contribuyente>> PaginarContribuyentesAsync(string buscar, FiltroFiscal filtro, CancellationToken cancellationToken) =>
        PaginarAsync<Contribuyente>($"""
            SELECT fiscal.pagina_contribuyentes({buscar}, {filtro.Desde}::date, {filtro.Hasta}::date,
                {filtro.Salto}, {filtro.Tamano}, {filtro.Estatus}, {filtro.Tipo}, {filtro.Documento})::text AS "Value"
            """, cancellationToken);

    public Task<PaginaFiscal<Comprobante>> PaginarComprobantesAsync(string numero, FiltroFiscal filtro, CancellationToken cancellationToken) =>
        PaginarAsync<Comprobante>($"""
            SELECT fiscal.pagina_comprobantes({numero}, {filtro.Desde}::date, {filtro.Hasta}::date,
                {filtro.Salto}, {filtro.Tamano})::text AS "Value"
            """, cancellationToken);

    private async Task<PaginaFiscal<T>> PaginarAsync<T>(FormattableString consulta, CancellationToken cancellationToken)
    {
        string json = await db.Database.SqlQuery<string>(consulta).SingleAsync(cancellationToken);
        return JsonSerializer.Deserialize<PaginaFiscal<T>>(json, JsonSerializerOptions.Web)
            ?? throw new InvalidDataException("Página fiscal inválida.");
    }

    public async Task<CatalogosFiscales> CatalogosAsync(CancellationToken cancellationToken) =>
        new(await db.Set<Estatus>().AsNoTracking().OrderBy(e => e.Codigo).ToListAsync(cancellationToken),
            await db.Set<TipoContribuyente>().AsNoTracking().OrderBy(t => t.Codigo).ToListAsync(cancellationToken),
            await db.Set<TipoDocumento>().AsNoTracking().OrderBy(t => t.Codigo).ToListAsync(cancellationToken),
            await db.Set<ParametroImpuesto>().AsNoTracking().OrderBy(p => p.Impuesto)
                .ThenBy(p => p.VigenteDesde).ToListAsync(cancellationToken));

    public async Task<IReadOnlyList<Contribuyente>> ContribuyentesAsync(string? numero, CancellationToken cancellationToken) =>
        await db.Set<Contribuyente>().AsNoTracking()
            .Where(c => numero == null || c.RncCedula == numero)
            .OrderBy(c => c.Nombre).ThenBy(c => c.RncCedula).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Comprobante>> ComprobantesAsync(string? numero, CancellationToken cancellationToken) =>
        await db.Set<Comprobante>().AsNoTracking()
            .Where(c => numero == null || c.RncCedula == numero)
            .OrderBy(c => c.RncCedula).ThenBy(c => c.Ncf).ToListAsync(cancellationToken);
}

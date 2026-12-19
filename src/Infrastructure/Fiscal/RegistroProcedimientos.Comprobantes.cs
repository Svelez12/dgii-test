
namespace Infrastructure.Fiscal;

using Application.Fiscal;
using Domain.Fiscal;

internal sealed partial class RegistroProcedimientos
{
    public Task<PaginaFiscal<Comprobante>> PaginarComprobantesAsync(string numero, FiltroFiscal filtro, CancellationToken cancellationToken) =>
        PaginarAsync<Comprobante>("CALL fiscal.paginar_comprobantes($1,$2,$3,$4,$5,NULL)", numero, filtro, cancellationToken);

    public Task<IReadOnlyList<Comprobante>> ComprobantesAsync(string? numero, CancellationToken cancellationToken) =>
        ConsultarAsync<Comprobante>("CALL fiscal.listar_comprobantes($1, NULL)", numero, cancellationToken);
}

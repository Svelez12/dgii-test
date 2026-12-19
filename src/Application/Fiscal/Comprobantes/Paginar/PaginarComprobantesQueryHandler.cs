
namespace Application.Fiscal.Comprobantes.Paginar;

using Application.Abstractions.Messaging;
using Domain.Fiscal;
using SharedKernel;

internal sealed class PaginarComprobantesQueryHandler(IRegistroFiscal registro)
    : IQueryHandler<PaginarComprobantesQuery, PaginaFiscal<Comprobante>?>
{
    public async Task<Result<PaginaFiscal<Comprobante>?>> Handle(
        PaginarComprobantesQuery query,
        CancellationToken cancellationToken)
    {
        if ((await registro.ContribuyentesAsync(query.Id, cancellationToken)).Count == 0)
        {
            return Result.Success<PaginaFiscal<Comprobante>?>(null);
        }

        PaginaFiscal<Comprobante> pagina = await registro.PaginarComprobantesAsync(query.Id, query.Filtro, cancellationToken);
        return Result.Success<PaginaFiscal<Comprobante>?>(pagina);
    }
}

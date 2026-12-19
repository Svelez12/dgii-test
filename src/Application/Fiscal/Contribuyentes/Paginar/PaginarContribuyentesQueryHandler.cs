
namespace Application.Fiscal.Contribuyentes.Paginar;

using Application.Abstractions.Messaging;
using Domain.Fiscal;
using SharedKernel;

internal sealed class PaginarContribuyentesQueryHandler(IRegistroFiscal registro)
    : IQueryHandler<PaginarContribuyentesQuery, PaginaFiscal<Contribuyente>>
{
    public async Task<Result<PaginaFiscal<Contribuyente>>> Handle(
        PaginarContribuyentesQuery query,
        CancellationToken cancellationToken)
    {
        return await registro.PaginarContribuyentesAsync(query.Buscar, query.Filtro, cancellationToken);
    }
}

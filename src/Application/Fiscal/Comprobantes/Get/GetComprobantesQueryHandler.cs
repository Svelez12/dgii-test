
namespace Application.Fiscal.Comprobantes.Get;

using Application.Abstractions.Messaging;
using Domain.Fiscal;
using SharedKernel;

internal sealed class GetComprobantesQueryHandler(IRegistroFiscal registro)
    : IQueryHandler<GetComprobantesQuery, IReadOnlyList<Comprobante>>
{
    public async Task<Result<IReadOnlyList<Comprobante>>> Handle(GetComprobantesQuery query, CancellationToken cancellationToken)
    {
        IReadOnlyList<Comprobante> filas = await registro.ComprobantesAsync(null, cancellationToken);
        return Result.Success(filas);
    }
}

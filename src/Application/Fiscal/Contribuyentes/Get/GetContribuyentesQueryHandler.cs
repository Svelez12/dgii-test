
namespace Application.Fiscal.Contribuyentes.Get;

using Application.Abstractions.Messaging;
using Domain.Fiscal;
using SharedKernel;

internal sealed class GetContribuyentesQueryHandler(IRegistroFiscal registro)
    : IQueryHandler<GetContribuyentesQuery, IReadOnlyList<Contribuyente>>
{
    public async Task<Result<IReadOnlyList<Contribuyente>>> Handle(GetContribuyentesQuery query, CancellationToken cancellationToken)
    {
        IReadOnlyList<Contribuyente> filas = await registro.ContribuyentesAsync(null, cancellationToken);
        return Result.Success(filas);
    }
}

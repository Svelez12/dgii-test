
namespace Application.Fiscal.Contribuyentes.GetComprobantes;

using Application.Abstractions.Messaging;
using Domain.Fiscal;
using Microsoft.Extensions.Logging;
using SharedKernel;

public sealed partial class GetContribuyenteComprobantesQueryHandler(
    IRegistroFiscal registro,
    ILogger<GetContribuyenteComprobantesQueryHandler> logger)
    : IQueryHandler<GetContribuyenteComprobantesQuery, Detalle?>
{
    public async Task<Result<Detalle?>> Handle(GetContribuyenteComprobantesQuery query, CancellationToken cancellationToken)
    {
        Contribuyente? persona = (await registro.ContribuyentesAsync(query.Id, cancellationToken)).SingleOrDefault();
        if (persona is null)
        {
            return Result.Success<Detalle?>(null);
        }

        IReadOnlyList<Comprobante> filas = await registro.ComprobantesAsync(query.Id, cancellationToken);
        if (persona.RncCedula != query.Id || filas.Any(c => c.RncCedula != query.Id) ||
            filas.DistinctBy(c => c.Ncf).Count() != filas.Count)
        {
            RegistroInvalido();
            throw new InvalidDataException("Registro fiscal inconsistente.");
        }

        return Result.Success<Detalle?>(new Detalle(persona, filas));
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Comprobantes duplicados o identificadores inconsistentes.")]
    private partial void RegistroInvalido();
}

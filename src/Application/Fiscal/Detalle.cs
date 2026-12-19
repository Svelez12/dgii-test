
namespace Application.Fiscal;

using Domain.Fiscal;

public sealed record Detalle(Contribuyente Contribuyente, IReadOnlyList<Comprobante> Comprobantes)
{
    public decimal TotalItbis => Comprobantes.Sum(c => c.Itbis);
}

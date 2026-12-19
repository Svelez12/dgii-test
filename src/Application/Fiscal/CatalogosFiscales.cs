
namespace Application.Fiscal;

using Domain.Fiscal;

public sealed record CatalogosFiscales(
    IReadOnlyList<Estatus> Estatus,
    IReadOnlyList<TipoContribuyente> TiposContribuyente,
    IReadOnlyList<TipoDocumento> TiposDocumento,
    IReadOnlyList<ParametroImpuesto> Impuestos);

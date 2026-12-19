
namespace Application.Fiscal.Contribuyentes.Paginar;

using Application.Abstractions.Messaging;
using Domain.Fiscal;

public sealed record PaginarContribuyentesQuery(string Buscar, FiltroFiscal Filtro)
    : IQuery<PaginaFiscal<Contribuyente>>;

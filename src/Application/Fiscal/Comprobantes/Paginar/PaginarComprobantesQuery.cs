
namespace Application.Fiscal.Comprobantes.Paginar;

using Application.Abstractions.Messaging;
using Domain.Fiscal;

public sealed record PaginarComprobantesQuery(string Id, FiltroFiscal Filtro)
    : IQuery<PaginaFiscal<Comprobante>?>;

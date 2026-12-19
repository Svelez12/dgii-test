
namespace Application.Fiscal.Contribuyentes.GetComprobantes;

using Application.Abstractions.Messaging;

public sealed record GetContribuyenteComprobantesQuery(string Id) : IQuery<Detalle?>;

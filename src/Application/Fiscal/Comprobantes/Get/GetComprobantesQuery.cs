
namespace Application.Fiscal.Comprobantes.Get;

using Application.Abstractions.Messaging;
using Domain.Fiscal;

public sealed record GetComprobantesQuery : IQuery<IReadOnlyList<Comprobante>>;


namespace Application.Fiscal.Contribuyentes.Get;

using Application.Abstractions.Messaging;
using Domain.Fiscal;

public sealed record GetContribuyentesQuery : IQuery<IReadOnlyList<Contribuyente>>;

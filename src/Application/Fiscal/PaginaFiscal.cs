namespace Application.Fiscal;

/// <summary>Contiene las filas visibles y los totales del conjunto filtrado completo.</summary>
public sealed record PaginaFiscal<T>(IReadOnlyList<T> Filas, long Total, decimal? TotalItbis = null);


namespace Application.Fiscal;

using Domain.Fiscal;

/// <summary>
/// Define las consultas de catálogos, contribuyentes y comprobantes fiscales.
/// </summary>
public interface IRegistroFiscal
{
    /// <summary>Busca por nombre o documento y filtra por actividad en el período solicitado.</summary>
    Task<PaginaFiscal<Contribuyente>> PaginarContribuyentesAsync(string buscar, FiltroFiscal filtro, CancellationToken cancellationToken);

    /// <summary>Devuelve una página de comprobantes y el ITBIS total del período para el documento indicado.</summary>
    Task<PaginaFiscal<Comprobante>> PaginarComprobantesAsync(string numero, FiltroFiscal filtro, CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene los estatus, los tipos de contribuyente y de documento y las tasas de impuestos
    /// con sus fechas de vigencia.
    /// </summary>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>Los catálogos y parámetros fiscales registrados.</returns>
    Task<CatalogosFiscales> CatalogosAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Consulta los contribuyentes por RNC o cédula.
    /// </summary>
    /// <param name="numero">RNC o cédula exactos, o <see langword="null"/> para obtener todos los contribuyentes.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>Los contribuyentes que coinciden con el filtro, o una lista vacía si no hay coincidencias.</returns>
    Task<IReadOnlyList<Contribuyente>> ContribuyentesAsync(string? numero, CancellationToken cancellationToken);

    /// <summary>
    /// Consulta los comprobantes fiscales por RNC o cédula del contribuyente.
    /// </summary>
    /// <param name="numero">RNC o cédula del contribuyente, o <see langword="null"/> para obtener todos los comprobantes.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>Los comprobantes que coinciden con el filtro, o una lista vacía si no hay coincidencias.</returns>
    Task<IReadOnlyList<Comprobante>> ComprobantesAsync(string? numero, CancellationToken cancellationToken);
}

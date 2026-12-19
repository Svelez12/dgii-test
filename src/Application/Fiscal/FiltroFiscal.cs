namespace Application.Fiscal;

/// <summary>Define una página y un intervalo inclusivo de fechas de emisión.</summary>
public sealed record FiltroFiscal(
    int Pagina = 1,
    int Tamano = 5,
    DateOnly? Desde = null,
    DateOnly? Hasta = null,
    string? Estatus = null,
    string? Tipo = null,
    string? Documento = null)
{
    public bool EsValido => Tamano is >= 1 and <= 100 && Pagina > 0 &&
        (long)(Pagina - 1) * Tamano <= int.MaxValue && !(Desde > Hasta);

    public int Salto => checked((Pagina - 1) * Tamano);
}

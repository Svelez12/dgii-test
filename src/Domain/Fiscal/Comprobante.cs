
namespace Domain.Fiscal;

using System.Text.Json.Serialization;

public sealed record Comprobante(
    string RncCedula,
    [property: JsonPropertyName("NCF")] string Ncf,
    decimal Monto,
    DateOnly FechaEmision,
    decimal TasaItbis)
{
    public decimal Itbis => decimal.Round(Monto * TasaItbis / 100m, 2, MidpointRounding.AwayFromZero);

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? Itbis18 => TasaItbis == 18m ? Itbis : null;
}

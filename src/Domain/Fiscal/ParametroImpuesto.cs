namespace Domain.Fiscal;

public sealed record ParametroImpuesto(string Impuesto, DateOnly VigenteDesde, decimal Porcentaje);

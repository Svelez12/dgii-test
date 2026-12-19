
namespace SharedKernel;

using System.Globalization;
using SharedKernel.Localization;

public record Error
{
    private readonly string _description;
    private readonly string? _argument;
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);
    public static readonly Error NullValue = new(
        "General.Null",
        "Null value was provided",
        ErrorType.Failure);

    public Error(string code, string description, ErrorType type, string? argument = null)
    {
        Code = code;
        _description = description;
        _argument = argument;
        Type = type;
    }

    public string Code { get; }

    public string Description => _argument is null
        ? Messages.Get(Code, _description)
        : string.Format(CultureInfo.CurrentCulture, Messages.Get(Code, _description), _argument);

    public ErrorType Type { get; }

    public static Error Failure(string code, string description) =>
        new(code, description, ErrorType.Failure);

    public static Error NotFound(string code, string description, string? argument = null) =>
        new(code, description, ErrorType.NotFound, argument);

    public static Error Problem(string code, string description, string? argument = null) =>
        new(code, description, ErrorType.Problem, argument);

    public static Error Conflict(string code, string description) =>
        new(code, description, ErrorType.Conflict);
}


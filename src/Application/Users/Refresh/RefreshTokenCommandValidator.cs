
namespace Application.Users.Refresh;

using FluentValidation;
using SharedKernel.Localization;

internal sealed class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(c => c.RefreshToken).NotEmpty().WithName(_ => Messages.Get("Fields.RefreshToken", "RefreshToken"));
    }
}


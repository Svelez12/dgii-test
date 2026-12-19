
namespace Application.Users.Register;

using FluentValidation;
using SharedKernel.Localization;

internal sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(c => c.FirstName).NotEmpty().WithName(_ => Messages.Get("Fields.FirstName", "FirstName"));
        RuleFor(c => c.LastName).NotEmpty().WithName(_ => Messages.Get("Fields.LastName", "LastName"));
        RuleFor(c => c.Email).NotEmpty().EmailAddress().WithName(_ => Messages.Get("Fields.Email", "Email"));
        RuleFor(c => c.Password).NotEmpty().MinimumLength(8).WithName(_ => Messages.Get("Fields.Password", "Password"));
    }
}


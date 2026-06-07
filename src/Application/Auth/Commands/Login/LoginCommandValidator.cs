using FluentValidation;

namespace BaseTemplate.Application.Auth.Commands.Login;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithErrorCode("VALIDATION_REQUIRED")
            .EmailAddress().WithErrorCode("VALIDATION_INVALID_FORMAT");

        RuleFor(x => x.Password)
            .NotEmpty().WithErrorCode("VALIDATION_REQUIRED")
            .MinimumLength(6).WithErrorCode("VALIDATION_MIN_LENGTH");
    }
}

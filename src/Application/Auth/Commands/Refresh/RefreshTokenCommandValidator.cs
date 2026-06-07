using FluentValidation;

namespace BaseTemplate.Application.Auth.Commands.Refresh;

public sealed class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithErrorCode("VALIDATION_REQUIRED");
    }
}

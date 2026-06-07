using FluentValidation;

namespace BaseTemplate.Application.Permissions.Commands.CreatePermission;

public sealed class CreatePermissionCommandValidator : AbstractValidator<CreatePermissionCommand>
{
    public CreatePermissionCommandValidator()
    {
        RuleFor(x => x.Resource)
            .NotEmpty().WithMessage("Resource é obrigatório.")
            .MaximumLength(50).WithMessage("Resource deve ter no máximo 50 caracteres.")
            .Matches("^[a-z0-9-]+$").WithMessage("Resource deve conter apenas letras minúsculas, números e hífens.");

        RuleFor(x => x.Action)
            .NotEmpty().WithMessage("Action é obrigatória.")
            .MaximumLength(50).WithMessage("Action deve ter no máximo 50 caracteres.")
            .Matches("^[a-z0-9-]+$").WithMessage("Action deve conter apenas letras minúsculas, números e hífens.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Descrição deve ter no máximo 500 caracteres.")
            .When(x => x.Description is not null);
    }
}

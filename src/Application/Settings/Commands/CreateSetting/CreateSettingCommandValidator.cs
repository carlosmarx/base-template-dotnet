using BaseTemplate.Domain.Entities;
using FluentValidation;

namespace BaseTemplate.Application.Settings.Commands.CreateSetting;

public sealed class CreateSettingCommandValidator : AbstractValidator<CreateSettingCommand>
{
    private static readonly string[] ValidTypes =
    [
        SystemSetting.SettingType.String,
        SystemSetting.SettingType.Int,
        SystemSetting.SettingType.Bool,
        SystemSetting.SettingType.Json
    ];

    public CreateSettingCommandValidator()
    {
        RuleFor(x => x.Key)
            .NotEmpty().WithMessage("Chave é obrigatória.")
            .MaximumLength(200).WithMessage("Chave deve ter no máximo 200 caracteres.")
            .Matches("^[a-zA-Z0-9_.:/-]+$").WithMessage("Chave contém caracteres inválidos.");

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Tipo é obrigatório.")
            .Must(t => ValidTypes.Contains(t)).WithMessage($"Tipo deve ser um de: {string.Join(", ", ValidTypes)}.");
    }
}

namespace BaseTemplate.Domain.Common;

public sealed record Error(string Code, string Message, string? Field = null)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static Error NotFound(string resource, string id) =>
        new($"{resource.ToUpper()}_NOT_FOUND", $"{resource} '{id}' não encontrado.");

    public static Error Conflict(string code, string message) =>
        new(code, message);

    public static Error Validation(string field, string message) =>
        new("VALIDATION_ERROR", message, field);

    public static Error BusinessRule(string code, string message) =>
        new(code, message);

    public static Error Unauthorized(string code = "AUTH_UNAUTHORIZED", string message = "Não autorizado.") =>
        new(code, message);

    public static Error Forbidden(string message = "Permissão insuficiente.") =>
        new("FORBIDDEN", message);
}

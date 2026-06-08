namespace BaseTemplate.Application.Audit.Dtos;

public sealed record AuditLogResponse(
    Guid Id,
    string EntityName,
    string? EntityId,
    string Action,
    Guid? UserId,
    string? UserEmail,
    string? OldValues,
    string? NewValues,
    string? IpAddress,
    string? UserAgent,
    string? CorrelationId,
    DateTime Timestamp);

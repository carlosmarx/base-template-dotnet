namespace BaseTemplate.Application.Audit.Queries.GetAuditLogs;

public sealed record GetAuditLogsQuery(
    string? EntityName = null,
    Guid? UserId = null,
    string? Action = null,
    DateTime? From = null,
    DateTime? To = null,
    int Page = 1,
    int PageSize = 20);

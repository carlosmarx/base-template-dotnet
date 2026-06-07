using BaseTemplate.Domain.Abstractions;

namespace BaseTemplate.Domain.Entities;

public sealed class AuditLog : BaseEntity
{
    private AuditLog() { }

    public string EntityName { get; private set; } = string.Empty;
    public string? EntityId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public Guid? UserId { get; private set; }
    public string? OldValues { get; private set; }
    public string? NewValues { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public string? CorrelationId { get; private set; }
    public DateTime Timestamp { get; private set; }

    public User? User { get; private set; }

    public static class Actions
    {
        public const string Create = "CREATE";
        public const string Update = "UPDATE";
        public const string Delete = "DELETE";
        public const string Login = "LOGIN";
        public const string Logout = "LOGOUT";
    }

    public static AuditLog Create(
        string entityName,
        string action,
        Guid? userId = null,
        string? entityId = null,
        string? oldValues = null,
        string? newValues = null,
        string? ipAddress = null,
        string? userAgent = null,
        string? correlationId = null) =>
        new()
        {
            EntityName = entityName,
            EntityId = entityId,
            Action = action,
            UserId = userId,
            OldValues = oldValues,
            NewValues = newValues,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            CorrelationId = correlationId,
            Timestamp = DateTime.UtcNow
        };
}

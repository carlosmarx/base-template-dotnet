using System.Text.Json;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Abstractions;
using BaseTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace BaseTemplate.Infrastructure.Persistence.Interceptors;

public sealed class AuditInterceptor(
    ICurrentUser currentUser,
    ICorrelationIdAccessor correlationId,
    IHttpRequestInfo httpRequestInfo) : SaveChangesInterceptor
{
    private static readonly HashSet<string> SensitiveProperties =
        ["PasswordHash", "Hash", "Token", "Secret", "Value"];

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is null) return await base.SavingChangesAsync(eventData, result, cancellationToken);

        var entries = CollectAuditEntries(eventData.Context).ToList();
        if (entries.Count > 0)
            eventData.Context.Set<AuditLog>().AddRange(entries);

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private IEnumerable<AuditLog> CollectAuditEntries(DbContext context)
    {
        foreach (var entry in context.ChangeTracker.Entries<BaseEntity>()
            .Where(e => e.Entity is not AuditLog))
        {
            var action = entry.State switch
            {
                EntityState.Added => AuditLog.Actions.Create,
                EntityState.Modified => AuditLog.Actions.Update,
                EntityState.Deleted => AuditLog.Actions.Delete,
                _ => null
            };

            if (action is null) continue;

            var entityName = entry.Entity.GetType().Name;
            var entityId = entry.Property("Id").CurrentValue?.ToString();

            string? oldValues = null;
            string? newValues = null;

            if (action == AuditLog.Actions.Update)
            {
                var changed = GetChangedProperties(entry);
                if (changed.old.Count == 0) continue;
                oldValues = Serialize(changed.old);
                newValues = Serialize(changed.@new);
            }
            else if (action == AuditLog.Actions.Create)
            {
                newValues = Serialize(GetCurrentValues(entry));
            }

            yield return AuditLog.Create(
                entityName: entityName,
                action: action,
                userId: currentUser.Id,
                entityId: entityId,
                oldValues: oldValues,
                newValues: newValues,
                ipAddress: httpRequestInfo.IpAddress,
                userAgent: httpRequestInfo.UserAgent,
                correlationId: correlationId.CorrelationId);
        }
    }

    private static (Dictionary<string, object?> old, Dictionary<string, object?> @new)
        GetChangedProperties(EntityEntry<BaseEntity> entry)
    {
        var old = new Dictionary<string, object?>();
        var @new = new Dictionary<string, object?>();

        foreach (var prop in entry.Properties.Where(p => p.IsModified))
        {
            var name = prop.Metadata.Name;
            old[name] = Mask(name, prop.OriginalValue);
            @new[name] = Mask(name, prop.CurrentValue);
        }

        return (old, @new);
    }

    private static Dictionary<string, object?> GetCurrentValues(EntityEntry<BaseEntity> entry)
    {
        var values = new Dictionary<string, object?>();
        foreach (var prop in entry.Properties)
            values[prop.Metadata.Name] = Mask(prop.Metadata.Name, prop.CurrentValue);
        return values;
    }

    private static object? Mask(string propertyName, object? value) =>
        SensitiveProperties.Any(s => propertyName.Contains(s, StringComparison.OrdinalIgnoreCase))
            ? "***"
            : value;

    private static string Serialize(Dictionary<string, object?> dict) =>
        JsonSerializer.Serialize(dict, new JsonSerializerOptions
        {
            WriteIndented = false,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
}

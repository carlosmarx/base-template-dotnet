using BaseTemplate.Application.Audit.Dtos;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Common.Models;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Audit.Queries.GetAuditLogs;

public sealed class GetAuditLogsQueryHandler(IApplicationDbContext db)
{
    public async Task<Result<PagedResult<AuditLogResponse>>> Handle(
        GetAuditLogsQuery query, CancellationToken cancellationToken = default)
    {
        var pageSize = Math.Min(query.PageSize, 100);
        var page = Math.Max(query.Page, 1);

        var q = db.AuditLogs
            .AsNoTracking()
            .Include(a => a.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.EntityName))
            q = q.Where(a => a.EntityName == query.EntityName);

        if (query.UserId.HasValue)
            q = q.Where(a => a.UserId == query.UserId);

        if (!string.IsNullOrWhiteSpace(query.Action))
            q = q.Where(a => a.Action == query.Action.ToUpperInvariant());

        if (query.From.HasValue)
            q = q.Where(a => a.Timestamp >= query.From.Value);

        if (query.To.HasValue)
            q = q.Where(a => a.Timestamp <= query.To.Value);

        var total = await q.CountAsync(cancellationToken);

        var items = await q
            .OrderByDescending(a => a.Timestamp)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AuditLogResponse(
                a.Id,
                a.EntityName,
                a.EntityId,
                a.Action,
                a.UserId,
                a.User != null ? a.User.Email : null,
                a.OldValues,
                a.NewValues,
                a.IpAddress,
                a.UserAgent,
                a.CorrelationId,
                a.Timestamp))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<AuditLogResponse>>.Success(
            new PagedResult<AuditLogResponse>(items, page, pageSize, total));
    }
}

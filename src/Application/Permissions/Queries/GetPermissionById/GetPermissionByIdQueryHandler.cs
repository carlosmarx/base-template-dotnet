using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Permissions.Dtos;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Permissions.Queries.GetPermissionById;

public sealed class GetPermissionByIdQueryHandler(IApplicationDbContext db)
{
    public async Task<Result<PermissionResponse>> Handle(
        GetPermissionByIdQuery query, CancellationToken cancellationToken = default)
    {
        var p = await db.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == query.Id, cancellationToken);

        if (p is null)
            return Result<PermissionResponse>.Failure(Error.NotFound("Permission", query.Id.ToString()));

        return Result<PermissionResponse>.Success(
            new PermissionResponse(p.Id, p.Code, p.Resource, p.Action, p.Description, p.IsSystem));
    }
}

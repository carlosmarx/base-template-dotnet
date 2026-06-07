using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Permissions.Dtos;
using BaseTemplate.Application.Roles.Dtos;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Roles.Queries.GetRoleById;

public sealed class GetRoleByIdQueryHandler(IApplicationDbContext db)
{
    public async Task<Result<RoleDetailResponse>> Handle(
        GetRoleByIdQuery query, CancellationToken cancellationToken = default)
    {
        var role = await db.Roles
            .AsNoTracking()
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.Id == query.Id, cancellationToken);

        if (role is null)
            return Result<RoleDetailResponse>.Failure(Error.NotFound("Role", query.Id.ToString()));

        var permissions = role.RolePermissions
            .Select(rp => new PermissionResponse(
                rp.Permission.Id,
                rp.Permission.Code,
                rp.Permission.Resource,
                rp.Permission.Action,
                rp.Permission.Description,
                rp.Permission.IsSystem))
            .OrderBy(p => p.Code)
            .ToList();

        return Result<RoleDetailResponse>.Success(new RoleDetailResponse(
            role.Id,
            role.Name,
            role.Description,
            role.IsSystem,
            permissions,
            role.CreatedAt));
    }
}

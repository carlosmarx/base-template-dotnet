using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Permissions.Dtos;
using BaseTemplate.Application.Roles.Dtos;
using BaseTemplate.Domain.Common;
using BaseTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Roles.Commands.SetRolePermissions;

public sealed class SetRolePermissionsCommandHandler(IApplicationDbContext db)
{
    public async Task<Result<RoleDetailResponse>> Handle(
        SetRolePermissionsCommand command, CancellationToken cancellationToken = default)
    {
        var role = await db.Roles
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.Id == command.RoleId, cancellationToken);

        if (role is null)
            return Result<RoleDetailResponse>.Failure(Error.NotFound("Role", command.RoleId.ToString()));

        var permissions = await db.Permissions
            .Where(p => command.PermissionIds.Contains(p.Id))
            .ToListAsync(cancellationToken);

        var missingIds = command.PermissionIds.Except(permissions.Select(p => p.Id)).ToList();
        if (missingIds.Count > 0)
            return Result<RoleDetailResponse>.Failure(
                Error.NotFound("Permission", string.Join(", ", missingIds)));

        var toRemove = role.RolePermissions
            .Where(rp => !command.PermissionIds.Contains(rp.PermissionId))
            .ToList();

        foreach (var rp in toRemove)
            db.RolePermissions.Remove(rp);

        var existingIds = role.RolePermissions.Select(rp => rp.PermissionId).ToHashSet();
        foreach (var permId in command.PermissionIds.Where(id => !existingIds.Contains(id)))
            db.RolePermissions.Add(RolePermission.Create(role.Id, permId));

        await db.SaveChangesAsync(cancellationToken);

        var updatedRole = await db.Roles
            .AsNoTracking()
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .FirstAsync(r => r.Id == command.RoleId, cancellationToken);

        var permResponses = updatedRole.RolePermissions
            .Select(rp => new PermissionResponse(
                rp.Permission.Id, rp.Permission.Code, rp.Permission.Resource,
                rp.Permission.Action, rp.Permission.Description, rp.Permission.IsSystem))
            .OrderBy(p => p.Code)
            .ToList();

        return Result<RoleDetailResponse>.Success(new RoleDetailResponse(
            updatedRole.Id, updatedRole.Name, updatedRole.Description,
            updatedRole.IsSystem, permResponses, updatedRole.CreatedAt));
    }
}

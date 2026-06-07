using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Roles.Dtos;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Roles.Commands.UpdateRole;

public sealed class UpdateRoleCommandHandler(IApplicationDbContext db)
{
    public async Task<Result<RoleResponse>> Handle(
        UpdateRoleCommand command, CancellationToken cancellationToken = default)
    {
        var role = await db.Roles
            .Include(r => r.RolePermissions)
            .Include(r => r.UserRoles)
            .FirstOrDefaultAsync(r => r.Id == command.Id, cancellationToken);

        if (role is null)
            return Result<RoleResponse>.Failure(Error.NotFound("Role", command.Id.ToString()));

        if (role.IsSystem && !string.Equals(role.Name, command.Name.Trim(), StringComparison.Ordinal))
            return Result<RoleResponse>.Failure(
                Error.BusinessRule("ROLE_SYSTEM_PROTECTED", "Perfis de sistema não podem ser renomeados."));

        var nameConflict = await db.Roles
            .AnyAsync(r => r.Name == command.Name.Trim() && r.Id != command.Id, cancellationToken);

        if (nameConflict)
            return Result<RoleResponse>.Failure(
                Error.Conflict("ROLE_NAME_EXISTS", $"Já existe um perfil com o nome '{command.Name}'."));

        role.Update(command.Name, command.Description);
        await db.SaveChangesAsync(cancellationToken);

        return Result<RoleResponse>.Success(new RoleResponse(
            role.Id, role.Name, role.Description, role.IsSystem,
            role.RolePermissions.Count, role.UserRoles.Count, role.CreatedAt));
    }
}

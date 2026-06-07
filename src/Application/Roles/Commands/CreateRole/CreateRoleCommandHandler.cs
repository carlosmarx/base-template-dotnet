using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Roles.Dtos;
using BaseTemplate.Domain.Common;
using BaseTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Roles.Commands.CreateRole;

public sealed class CreateRoleCommandHandler(IApplicationDbContext db)
{
    public async Task<Result<RoleResponse>> Handle(
        CreateRoleCommand command, CancellationToken cancellationToken = default)
    {
        var nameExists = await db.Roles
            .AnyAsync(r => r.Name == command.Name.Trim(), cancellationToken);

        if (nameExists)
            return Result<RoleResponse>.Failure(
                Error.Conflict("ROLE_NAME_EXISTS", $"Já existe um perfil com o nome '{command.Name}'."));

        var role = Role.Create(command.Name, command.Description);
        db.Roles.Add(role);
        await db.SaveChangesAsync(cancellationToken);

        return Result<RoleResponse>.Success(new RoleResponse(
            role.Id, role.Name, role.Description, role.IsSystem, 0, 0, role.CreatedAt));
    }
}

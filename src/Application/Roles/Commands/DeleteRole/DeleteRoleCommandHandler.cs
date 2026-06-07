using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Roles.Commands.DeleteRole;

public sealed class DeleteRoleCommandHandler(IApplicationDbContext db)
{
    public async Task<Result> Handle(
        DeleteRoleCommand command, CancellationToken cancellationToken = default)
    {
        var role = await db.Roles
            .Include(r => r.UserRoles)
            .FirstOrDefaultAsync(r => r.Id == command.Id, cancellationToken);

        if (role is null)
            return Result.Failure(Error.NotFound("Role", command.Id.ToString()));

        if (role.IsSystem)
            return Result.Failure(
                Error.BusinessRule("ROLE_SYSTEM_PROTECTED", "Perfis de sistema não podem ser excluídos."));

        if (role.UserRoles.Count > 0)
            return Result.Failure(
                Error.Conflict("ROLE_HAS_USERS", "Não é possível excluir um perfil com usuários associados."));

        db.Roles.Remove(role);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

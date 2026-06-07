using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Users.Commands.DeleteUser;

public sealed class DeleteUserCommandHandler(IApplicationDbContext db, ICacheService cache)
{
    public async Task<Result> Handle(
        DeleteUserCommand command, CancellationToken cancellationToken = default)
    {
        var user = await db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == command.Id, cancellationToken);

        if (user is null)
            return Result.Failure(Error.NotFound("User", command.Id.ToString()));

        var systemRoleIds = user.UserRoles
            .Where(ur => ur.Role.IsSystem)
            .Select(ur => ur.RoleId)
            .ToList();

        if (systemRoleIds.Count > 0)
        {
            // RN001.6: block if no other user holds a system role
            var anotherAdminExists = await db.UserRoles
                .AnyAsync(ur => systemRoleIds.Contains(ur.RoleId) && ur.UserId != command.Id, cancellationToken);

            if (!anotherAdminExists)
                return Result.Failure(
                    Error.BusinessRule("USER_LAST_ADMIN", "Não é possível excluir o último usuário administrador."));
        }

        user.Delete(command.DeletedBy);
        await db.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync($"user:{user.Id}", cancellationToken);

        return Result.Success();
    }
}

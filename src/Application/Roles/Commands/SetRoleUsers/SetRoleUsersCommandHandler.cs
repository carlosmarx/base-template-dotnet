using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Common;
using BaseTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Roles.Commands.SetRoleUsers;

public sealed class SetRoleUsersCommandHandler(IApplicationDbContext db)
{
    public async Task<Result> Handle(
        SetRoleUsersCommand command, CancellationToken cancellationToken = default)
    {
        var role = await db.Roles
            .Include(r => r.UserRoles)
            .FirstOrDefaultAsync(r => r.Id == command.RoleId, cancellationToken);

        if (role is null)
            return Result.Failure(Error.NotFound("Role", command.RoleId.ToString()));

        var users = await db.Users
            .Where(u => command.UserIds.Contains(u.Id))
            .ToListAsync(cancellationToken);

        var missingIds = command.UserIds.Except(users.Select(u => u.Id)).ToList();
        if (missingIds.Count > 0)
            return Result.Failure(Error.NotFound("User", string.Join(", ", missingIds)));

        var toRemove = role.UserRoles
            .Where(ur => !command.UserIds.Contains(ur.UserId))
            .ToList();

        foreach (var ur in toRemove)
            db.UserRoles.Remove(ur);

        var existingIds = role.UserRoles.Select(ur => ur.UserId).ToHashSet();
        foreach (var userId in command.UserIds.Where(id => !existingIds.Contains(id)))
            db.UserRoles.Add(UserRole.Create(userId, role.Id));

        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

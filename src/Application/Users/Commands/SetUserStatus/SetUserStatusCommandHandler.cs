using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Users.Dtos;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Users.Commands.SetUserStatus;

public sealed class SetUserStatusCommandHandler(IApplicationDbContext db, ICacheService cache)
{
    public async Task<Result<UserResponse>> Handle(
        SetUserStatusCommand command, CancellationToken cancellationToken = default)
    {
        var user = await db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == command.Id, cancellationToken);

        if (user is null)
            return Result<UserResponse>.Failure(Error.NotFound("User", command.Id.ToString()));

        if (command.IsActive) user.Activate();
        else user.Deactivate();

        await db.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync($"user:{user.Id}", cancellationToken);

        return Result<UserResponse>.Success(new UserResponse(
            user.Id, user.FirstName, user.LastName, user.FullName, user.Email,
            user.IsActive, user.LastLoginAt,
            user.UserRoles.Select(ur => new UserRoleDto(ur.Role.Id, ur.Role.Name)).ToList(),
            user.CreatedAt));
    }
}

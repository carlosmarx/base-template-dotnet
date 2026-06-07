using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Users.Dtos;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandHandler(IApplicationDbContext db, ICacheService cache)
{
    public async Task<Result<UserResponse>> Handle(
        UpdateUserCommand command, CancellationToken cancellationToken = default)
    {
        var user = await db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == command.Id, cancellationToken);

        if (user is null)
            return Result<UserResponse>.Failure(Error.NotFound("User", command.Id.ToString()));

        if (command.Email is not null)
        {
            var normalizedEmail = command.Email.Trim().ToLowerInvariant();
            var emailConflict = await db.Users
                .AnyAsync(u => u.Email == normalizedEmail && u.Id != command.Id, cancellationToken);

            if (emailConflict)
                return Result<UserResponse>.Failure(
                    Error.Conflict("USER_EMAIL_ALREADY_EXISTS", $"Já existe um usuário com o e-mail '{command.Email}'."));

            if (user.Email != normalizedEmail)
                user.ChangeEmail(command.Email);
        }

        user.Update(command.FirstName, command.LastName);
        await db.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync($"user:{user.Id}", cancellationToken);

        return Result<UserResponse>.Success(new UserResponse(
            user.Id, user.FirstName, user.LastName, user.FullName, user.Email,
            user.IsActive, user.LastLoginAt,
            user.UserRoles.Select(ur => new UserRoleDto(ur.Role.Id, ur.Role.Name)).ToList(),
            user.CreatedAt));
    }
}

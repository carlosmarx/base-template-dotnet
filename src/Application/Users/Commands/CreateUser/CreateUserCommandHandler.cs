using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Users.Dtos;
using BaseTemplate.Domain.Common;
using BaseTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Users.Commands.CreateUser;

public sealed class CreateUserCommandHandler(IApplicationDbContext db, IPasswordHasher hasher)
{
    public async Task<Result<UserResponse>> Handle(
        CreateUserCommand command, CancellationToken cancellationToken = default)
    {
        var emailExists = await db.Users
            .AnyAsync(u => u.Email == command.Email.Trim().ToLowerInvariant(), cancellationToken);

        if (emailExists)
            return Result<UserResponse>.Failure(
                Error.Conflict("USER_EMAIL_ALREADY_EXISTS", $"Já existe um usuário com o e-mail '{command.Email}'."));

        var passwordHash = hasher.Hash(command.Password);
        var user = User.Create(command.FirstName, command.LastName, command.Email, passwordHash);
        db.Users.Add(user);

        if (command.RoleIds is { Count: > 0 })
        {
            var roles = await db.Roles
                .Where(r => command.RoleIds.Contains(r.Id))
                .ToListAsync(cancellationToken);

            foreach (var role in roles)
                db.UserRoles.Add(UserRole.Create(user.Id, role.Id));
        }

        await db.SaveChangesAsync(cancellationToken);

        return Result<UserResponse>.Success(new UserResponse(
            user.Id, user.FirstName, user.LastName, user.FullName, user.Email,
            user.IsActive, null, [], user.CreatedAt));
    }
}

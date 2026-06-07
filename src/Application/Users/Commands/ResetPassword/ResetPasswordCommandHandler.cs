using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Users.Commands.ResetPassword;

public sealed class ResetPasswordCommandHandler(IApplicationDbContext db, IPasswordHasher hasher, ICacheService cache)
{
    public async Task<Result> Handle(
        ResetPasswordCommand command, CancellationToken cancellationToken = default)
    {
        var user = await db.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Id == command.UserId, cancellationToken);

        if (user is null)
            return Result.Failure(Error.NotFound("User", command.UserId.ToString()));

        user.ChangePassword(hasher.Hash(command.NewPassword));

        // RN001.4: Revoke all active refresh tokens
        foreach (var token in user.RefreshTokens.Where(t => t.IsActive))
            token.Revoke("system");

        await db.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync($"user:{user.Id}", cancellationToken);

        return Result.Success();
    }
}

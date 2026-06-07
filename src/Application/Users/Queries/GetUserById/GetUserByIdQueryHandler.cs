using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Users.Dtos;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Users.Queries.GetUserById;

public sealed class GetUserByIdQueryHandler(IApplicationDbContext db, ICacheService cache)
{
    public async Task<Result<UserResponse>> Handle(
        GetUserByIdQuery query, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"user:{query.Id}";

        var cached = await cache.GetAsync<UserResponse>(cacheKey, cancellationToken);
        if (cached is not null)
            return Result<UserResponse>.Success(cached);

        var user = await db.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == query.Id, cancellationToken);

        if (user is null)
            return Result<UserResponse>.Failure(Error.NotFound("User", query.Id.ToString()));

        var response = new UserResponse(
            user.Id, user.FirstName, user.LastName, user.FullName, user.Email,
            user.IsActive, user.LastLoginAt,
            user.UserRoles.Select(ur => new UserRoleDto(ur.Role.Id, ur.Role.Name)).ToList(),
            user.CreatedAt);

        await cache.SetAsync(cacheKey, response, TimeSpan.FromMinutes(5), cancellationToken);

        return Result<UserResponse>.Success(response);
    }
}

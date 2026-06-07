using BaseTemplate.Application.Auth.Dtos;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Auth.Queries.GetCurrentUser;

public sealed class GetCurrentUserQueryHandler
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;

    public GetCurrentUserQueryHandler(IApplicationDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<Result<CurrentUserResponse>> Handle(CancellationToken ct = default)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.Id is null)
            return Result<CurrentUserResponse>.Failure(Error.Unauthorized());

        var user = await _db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == _currentUser.Id.Value, ct);

        if (user is null)
            return Result<CurrentUserResponse>.Failure(Error.NotFound("User", _currentUser.Id.ToString()!));

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var permissions = _currentUser.Permissions.ToList();

        return Result<CurrentUserResponse>.Success(new CurrentUserResponse(
            user.Id, user.FirstName, user.LastName, user.Email, roles, permissions));
    }
}

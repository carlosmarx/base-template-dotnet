using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Permissions.Dtos;
using BaseTemplate.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Permissions.Commands.UpdatePermission;

public sealed class UpdatePermissionCommandHandler(IApplicationDbContext db)
{
    public async Task<Result<PermissionResponse>> Handle(
        UpdatePermissionCommand command, CancellationToken cancellationToken = default)
    {
        var permission = await db.Permissions
            .FirstOrDefaultAsync(p => p.Id == command.Id, cancellationToken);

        if (permission is null)
            return Result<PermissionResponse>.Failure(Error.NotFound("Permission", command.Id.ToString()));

        permission.UpdateDescription(command.Description);
        await db.SaveChangesAsync(cancellationToken);

        return Result<PermissionResponse>.Success(
            new PermissionResponse(permission.Id, permission.Code, permission.Resource,
                permission.Action, permission.Description, permission.IsSystem));
    }
}

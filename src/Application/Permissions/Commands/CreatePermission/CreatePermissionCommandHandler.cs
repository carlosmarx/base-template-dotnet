using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Permissions.Dtos;
using BaseTemplate.Domain.Common;
using BaseTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BaseTemplate.Application.Permissions.Commands.CreatePermission;

public sealed class CreatePermissionCommandHandler(IApplicationDbContext db)
{
    public async Task<Result<PermissionResponse>> Handle(
        CreatePermissionCommand command, CancellationToken cancellationToken = default)
    {
        var code = $"{command.Resource.Trim().ToLowerInvariant()}.{command.Action.Trim().ToLowerInvariant()}";

        var codeExists = await db.Permissions
            .AnyAsync(p => p.Code == code, cancellationToken);

        if (codeExists)
            return Result<PermissionResponse>.Failure(
                Error.Conflict("PERMISSION_CODE_EXISTS", $"Já existe uma permissão com o código '{code}'."));

        var permission = Permission.Create(command.Resource, command.Action, command.Description);
        db.Permissions.Add(permission);
        await db.SaveChangesAsync(cancellationToken);

        return Result<PermissionResponse>.Success(
            new PermissionResponse(permission.Id, permission.Code, permission.Resource,
                permission.Action, permission.Description, permission.IsSystem));
    }
}

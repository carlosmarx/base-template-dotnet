using BaseTemplate.Api.Authorization;
using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Roles.Commands.CreateRole;
using BaseTemplate.Application.Roles.Commands.DeleteRole;
using BaseTemplate.Application.Roles.Commands.SetRolePermissions;
using BaseTemplate.Application.Roles.Commands.SetRoleUsers;
using BaseTemplate.Application.Roles.Commands.UpdateRole;
using BaseTemplate.Application.Roles.Queries.GetRoleById;
using BaseTemplate.Application.Roles.Queries.GetRoles;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaseTemplate.Api.Controllers;

[Authorize]
public sealed class RolesController(
    GetRolesQueryHandler getRolesHandler,
    GetRoleByIdQueryHandler getRoleByIdHandler,
    CreateRoleCommandHandler createRoleHandler,
    UpdateRoleCommandHandler updateRoleHandler,
    DeleteRoleCommandHandler deleteRoleHandler,
    SetRolePermissionsCommandHandler setRolePermissionsHandler,
    SetRoleUsersCommandHandler setRoleUsersHandler,
    IValidator<CreateRoleCommand> createValidator,
    IValidator<UpdateRoleCommand> updateValidator) : ApiController
{
    [HttpGet]
    [HasPermission("roles.read")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sortBy = null,
        [FromQuery] string sortDirection = "desc",
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var pagination = new PaginationQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            SortBy = sortBy,
            SortDirection = sortDirection,
            Search = search
        };
        var result = await getRolesHandler.Handle(new GetRolesQuery(pagination), cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpGet("{id:guid}", Name = "GetRoleById")]
    [HasPermission("roles.read")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await getRoleByIdHandler.Handle(new GetRoleByIdQuery(id), cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpPost]
    [HasPermission("roles.create")]
    public async Task<IActionResult> Create([FromBody] CreateRoleCommand command, CancellationToken cancellationToken)
    {
        var validation = await createValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await createRoleHandler.Handle(command, cancellationToken);
        return FromResult(result, data => Created("GetRoleById", new { id = data.Id }, data, "Perfil criado com sucesso."));
    }

    [HttpPut("{id:guid}")]
    [HasPermission("roles.update")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoleRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateRoleCommand(id, request.Name, request.Description);
        var validation = await updateValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await updateRoleHandler.Handle(command, cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpDelete("{id:guid}")]
    [HasPermission("roles.delete")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await deleteRoleHandler.Handle(new DeleteRoleCommand(id), cancellationToken);
        return FromResult(result);
    }

    [HttpPut("{id:guid}/permissions")]
    [HasPermission("roles.update")]
    public async Task<IActionResult> SetPermissions(
        Guid id, [FromBody] SetRolePermissionsRequest request, CancellationToken cancellationToken)
    {
        var result = await setRolePermissionsHandler.Handle(
            new SetRolePermissionsCommand(id, request.PermissionIds), cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpPut("{id:guid}/users")]
    [HasPermission("roles.update")]
    public async Task<IActionResult> SetUsers(
        Guid id, [FromBody] SetRoleUsersRequest request, CancellationToken cancellationToken)
    {
        var result = await setRoleUsersHandler.Handle(
            new SetRoleUsersCommand(id, request.UserIds), cancellationToken);
        return FromResult(result);
    }
}

public sealed record UpdateRoleRequest(string Name, string? Description);
public sealed record SetRolePermissionsRequest(IReadOnlyList<Guid> PermissionIds);
public sealed record SetRoleUsersRequest(IReadOnlyList<Guid> UserIds);

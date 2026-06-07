using BaseTemplate.Api.Authorization;
using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Permissions.Commands.CreatePermission;
using BaseTemplate.Application.Permissions.Commands.UpdatePermission;
using BaseTemplate.Application.Permissions.Queries.GetPermissionById;
using BaseTemplate.Application.Permissions.Queries.GetPermissions;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaseTemplate.Api.Controllers;

[Authorize]
public sealed class PermissionsController(
    GetPermissionsQueryHandler getPermissionsHandler,
    GetPermissionByIdQueryHandler getPermissionByIdHandler,
    CreatePermissionCommandHandler createPermissionHandler,
    UpdatePermissionCommandHandler updatePermissionHandler,
    IValidator<CreatePermissionCommand> createValidator,
    IValidator<UpdatePermissionCommand> updateValidator) : ApiController
{
    [HttpGet]
    [HasPermission("permissions.read")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sortBy = null,
        [FromQuery] string sortDirection = "asc",
        [FromQuery] string? search = null,
        [FromQuery] string? resource = null,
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
        var result = await getPermissionsHandler.Handle(
            new GetPermissionsQuery(pagination, resource), cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpGet("{id:guid}", Name = "GetPermissionById")]
    [HasPermission("permissions.read")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await getPermissionByIdHandler.Handle(new GetPermissionByIdQuery(id), cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpPost]
    [HasPermission("permissions.create")]
    public async Task<IActionResult> Create([FromBody] CreatePermissionCommand command, CancellationToken cancellationToken)
    {
        var validation = await createValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await createPermissionHandler.Handle(command, cancellationToken);
        return FromResult(result, data => Created("GetPermissionById", new { id = data.Id }, data, "Permissão criada com sucesso."));
    }

    [HttpPut("{id:guid}")]
    [HasPermission("permissions.update")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePermissionRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdatePermissionCommand(id, request.Description);
        var validation = await updateValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await updatePermissionHandler.Handle(command, cancellationToken);
        return FromResult(result, data => Ok(data));
    }
}

public sealed record UpdatePermissionRequest(string? Description);

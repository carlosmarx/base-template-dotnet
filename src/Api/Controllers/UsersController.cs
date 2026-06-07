using BaseTemplate.Api.Authorization;
using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Users.Commands.CreateUser;
using BaseTemplate.Application.Users.Commands.DeleteUser;
using BaseTemplate.Application.Users.Commands.ResetPassword;
using BaseTemplate.Application.Users.Commands.SetUserStatus;
using BaseTemplate.Application.Users.Commands.UpdateUser;
using BaseTemplate.Application.Users.Queries.GetUserById;
using BaseTemplate.Application.Users.Queries.GetUsers;
using BaseTemplate.Application.Common.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaseTemplate.Api.Controllers;

[Authorize]
public sealed class UsersController(
    GetUsersQueryHandler getUsersHandler,
    GetUserByIdQueryHandler getUserByIdHandler,
    CreateUserCommandHandler createUserHandler,
    UpdateUserCommandHandler updateUserHandler,
    DeleteUserCommandHandler deleteUserHandler,
    SetUserStatusCommandHandler setStatusHandler,
    ResetPasswordCommandHandler resetPasswordHandler,
    ICurrentUser currentUser,
    IValidator<CreateUserCommand> createValidator,
    IValidator<UpdateUserCommand> updateValidator,
    IValidator<ResetPasswordCommand> resetValidator) : ApiController
{
    [HttpGet]
    [HasPermission("users.read")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sortBy = null,
        [FromQuery] string sortDirection = "desc",
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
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
        var result = await getUsersHandler.Handle(new GetUsersQuery(pagination, isActive), cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpGet("{id:guid}", Name = "GetUserById")]
    [HasPermission("users.read")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await getUserByIdHandler.Handle(new GetUserByIdQuery(id), cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpPost]
    [HasPermission("users.create")]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand command, CancellationToken cancellationToken)
    {
        var validation = await createValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await createUserHandler.Handle(command, cancellationToken);
        return FromResult(result, data => Created("GetUserById", new { id = data.Id }, data, "Usuário criado com sucesso."));
    }

    [HttpPut("{id:guid}")]
    [HasPermission("users.update")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateUserCommand(id, request.FirstName, request.LastName, request.Email);
        var validation = await updateValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await updateUserHandler.Handle(command, cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpDelete("{id:guid}")]
    [HasPermission("users.delete")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deletedBy = currentUser.Id ?? Guid.Empty;
        var result = await deleteUserHandler.Handle(new DeleteUserCommand(id, deletedBy), cancellationToken);
        return FromResult(result);
    }

    [HttpPatch("{id:guid}/status")]
    [HasPermission("users.update")]
    public async Task<IActionResult> SetStatus(Guid id, [FromBody] SetUserStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await setStatusHandler.Handle(new SetUserStatusCommand(id, request.IsActive), cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpPost("{id:guid}/reset-password")]
    [HasPermission("users.reset-password")]
    public async Task<IActionResult> ResetPassword(Guid id, [FromBody] ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        var command = new ResetPasswordCommand(id, request.NewPassword);
        var validation = await resetValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await resetPasswordHandler.Handle(command, cancellationToken);
        return FromResult(result);
    }
}

public sealed record UpdateUserRequest(string FirstName, string LastName, string? Email);
public sealed record SetUserStatusRequest(bool IsActive);
public sealed record ResetPasswordRequest(string NewPassword);

using BaseTemplate.Api.Authorization;
using BaseTemplate.Application.Common.Interfaces;
using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Customers.Commands.CreateCustomer;
using BaseTemplate.Application.Customers.Commands.DeleteCustomer;
using BaseTemplate.Application.Customers.Commands.UpdateCustomer;
using BaseTemplate.Application.Customers.Queries.GetCustomerById;
using BaseTemplate.Application.Customers.Queries.GetCustomers;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaseTemplate.Api.Controllers;

[Authorize]
public sealed class CustomersController(
    GetCustomersQueryHandler getCustomersHandler,
    GetCustomerByIdQueryHandler getCustomerByIdHandler,
    CreateCustomerCommandHandler createHandler,
    UpdateCustomerCommandHandler updateHandler,
    DeleteCustomerCommandHandler deleteHandler,
    ICurrentUser currentUser,
    IValidator<CreateCustomerCommand> createValidator,
    IValidator<UpdateCustomerCommand> updateValidator) : ApiController
{
    [HttpGet]
    [HasPermission("customers.read")]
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
        var result = await getCustomersHandler.Handle(new GetCustomersQuery(pagination, isActive), cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpGet("{id:guid}", Name = "GetCustomerById")]
    [HasPermission("customers.read")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await getCustomerByIdHandler.Handle(new GetCustomerByIdQuery(id), cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpPost]
    [HasPermission("customers.create")]
    public async Task<IActionResult> Create([FromBody] CreateCustomerCommand command, CancellationToken cancellationToken)
    {
        var validation = await createValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await createHandler.Handle(command, cancellationToken);
        return FromResult(result, data => Created("GetCustomerById", new { id = data.Id }, data, "Cliente criado com sucesso."));
    }

    [HttpPut("{id:guid}")]
    [HasPermission("customers.update")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateCustomerCommand(id, request.Name, request.Email, request.Phone, request.Notes);
        var validation = await updateValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await updateHandler.Handle(command, cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpDelete("{id:guid}")]
    [HasPermission("customers.delete")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deletedBy = currentUser.Id ?? Guid.Empty;
        var result = await deleteHandler.Handle(new DeleteCustomerCommand(id, deletedBy), cancellationToken);
        return FromResult(result);
    }
}

public sealed record UpdateCustomerRequest(string Name, string? Email, string? Phone, string? Notes);

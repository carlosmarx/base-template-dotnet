using BaseTemplate.Api.Authorization;
using BaseTemplate.Application.Addresses.Commands.CreateAddress;
using BaseTemplate.Application.Addresses.Commands.DeleteAddress;
using BaseTemplate.Application.Addresses.Commands.UpdateAddress;
using BaseTemplate.Application.Addresses.Queries.GetAddressesByCustomer;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaseTemplate.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/customers/{customerId:guid}/addresses")]
[Produces("application/json")]
public sealed class AddressesController(
    GetAddressesByCustomerQueryHandler getAddressesHandler,
    CreateAddressCommandHandler createHandler,
    UpdateAddressCommandHandler updateHandler,
    DeleteAddressCommandHandler deleteHandler,
    IValidator<CreateAddressCommand> createValidator,
    IValidator<UpdateAddressCommand> updateValidator) : ApiController
{
    [HttpGet]
    [HasPermission("addresses.read")]
    public async Task<IActionResult> GetAll(Guid customerId, CancellationToken cancellationToken)
    {
        var result = await getAddressesHandler.Handle(
            new GetAddressesByCustomerQuery(customerId), cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpPost]
    [HasPermission("addresses.create")]
    public async Task<IActionResult> Create(
        Guid customerId, [FromBody] CreateAddressRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateAddressCommand(
            customerId, request.Street, request.Number, request.Complement,
            request.Neighborhood, request.City, request.State, request.ZipCode, request.IsDefault);

        var validation = await createValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await createHandler.Handle(command, cancellationToken);
        return FromResult(result, data => Ok(data, "Endereço criado com sucesso."));
    }

    [HttpPut("{id:guid}")]
    [HasPermission("addresses.update")]
    public async Task<IActionResult> Update(
        Guid customerId, Guid id, [FromBody] UpdateAddressRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateAddressCommand(
            id, customerId, request.Street, request.Number, request.Complement,
            request.Neighborhood, request.City, request.State, request.ZipCode, request.IsDefault);

        var validation = await updateValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await updateHandler.Handle(command, cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpDelete("{id:guid}")]
    [HasPermission("addresses.delete")]
    public async Task<IActionResult> Delete(Guid customerId, Guid id, CancellationToken cancellationToken)
    {
        var result = await deleteHandler.Handle(
            new DeleteAddressCommand(id, customerId), cancellationToken);
        return FromResult(result);
    }
}

public sealed record CreateAddressRequest(
    string Street, string Number, string? Complement,
    string Neighborhood, string City, string State, string ZipCode, bool IsDefault);

public sealed record UpdateAddressRequest(
    string Street, string Number, string? Complement,
    string Neighborhood, string City, string State, string ZipCode, bool IsDefault);

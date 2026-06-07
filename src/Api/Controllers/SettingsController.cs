using BaseTemplate.Api.Authorization;
using BaseTemplate.Application.Common.Models;
using BaseTemplate.Application.Settings.Commands.CreateSetting;
using BaseTemplate.Application.Settings.Commands.DeleteSetting;
using BaseTemplate.Application.Settings.Commands.UpdateSetting;
using BaseTemplate.Application.Settings.Queries.GetSettingByKey;
using BaseTemplate.Application.Settings.Queries.GetSettings;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaseTemplate.Api.Controllers;

[Authorize]
public sealed class SettingsController(
    GetSettingsQueryHandler getSettingsHandler,
    GetSettingByKeyQueryHandler getSettingByKeyHandler,
    CreateSettingCommandHandler createSettingHandler,
    UpdateSettingCommandHandler updateSettingHandler,
    DeleteSettingCommandHandler deleteSettingHandler,
    IValidator<CreateSettingCommand> createValidator) : ApiController
{
    [HttpGet]
    [HasPermission("settings.read")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string sortDirection = "asc",
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var pagination = new PaginationQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            SortDirection = sortDirection,
            Search = search
        };
        var result = await getSettingsHandler.Handle(new GetSettingsQuery(pagination), cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpGet("{key}", Name = "GetSettingByKey")]
    [HasPermission("settings.read")]
    public async Task<IActionResult> GetByKey(string key, CancellationToken cancellationToken)
    {
        var result = await getSettingByKeyHandler.Handle(new GetSettingByKeyQuery(key), cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpPost]
    [HasPermission("settings.create")]
    public async Task<IActionResult> Create([FromBody] CreateSettingCommand command, CancellationToken cancellationToken)
    {
        var validation = await createValidator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var result = await createSettingHandler.Handle(command, cancellationToken);
        return FromResult(result, data => Created("GetSettingByKey", new { key = data.Key }, data, "Configuração criada com sucesso."));
    }

    [HttpPut("{key}")]
    [HasPermission("settings.update")]
    public async Task<IActionResult> Update(string key, [FromBody] UpdateSettingRequest request, CancellationToken cancellationToken)
    {
        var result = await updateSettingHandler.Handle(new UpdateSettingCommand(key, request.Value), cancellationToken);
        return FromResult(result, data => Ok(data));
    }

    [HttpDelete("{key}")]
    [HasPermission("settings.delete")]
    public async Task<IActionResult> Delete(string key, CancellationToken cancellationToken)
    {
        var result = await deleteSettingHandler.Handle(new DeleteSettingCommand(key), cancellationToken);
        return FromResult(result);
    }
}

public sealed record UpdateSettingRequest(string? Value);

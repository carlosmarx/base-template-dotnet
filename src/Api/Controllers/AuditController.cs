using BaseTemplate.Api.Authorization;
using BaseTemplate.Application.Audit.Queries.GetAuditLogs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaseTemplate.Api.Controllers;

[Authorize]
public sealed class AuditController(GetAuditLogsQueryHandler handler) : ApiController
{
    [HttpGet]
    [HasPermission("audit.read")]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? entityName,
        [FromQuery] Guid? userId,
        [FromQuery] string? action,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAuditLogsQuery(entityName, userId, action, from, to, page, pageSize);
        var result = await handler.Handle(query, cancellationToken);
        return FromResult(result, data => Ok(data));
    }
}

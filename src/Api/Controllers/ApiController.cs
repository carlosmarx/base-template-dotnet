using BaseTemplate.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace BaseTemplate.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public abstract class ApiController : ControllerBase
{
    protected IActionResult Ok<T>(T data, string message = "Success") =>
        base.Ok(new ApiResponse<T>(true, message, data));

    protected IActionResult Created<T>(string routeName, object routeValues, T data, string message = "Created") =>
        base.CreatedAtRoute(routeName, routeValues, new ApiResponse<T>(true, message, data));

    protected IActionResult NoContent() => base.NoContent();

    protected IActionResult FromResult<T>(Result<T> result, Func<T, IActionResult> onSuccess) =>
        result.IsSuccess ? onSuccess(result.Value) : HandleFailure(result);

    protected IActionResult FromResult(Result result) =>
        result.IsSuccess ? Ok("Operation completed") : HandleFailure(result);

    private IActionResult HandleFailure(Result result)
    {
        var error = result.Error;
        var statusCode = DetermineStatusCode(error.Code);
        return StatusCode(statusCode, new ApiErrorResponse(false, error.Message,
            [new ApiError(error.Code, error.Field, error.Message)]));
    }

    private static int DetermineStatusCode(string code) => code switch
    {
        var c when c.EndsWith("_NOT_FOUND") => 404,
        var c when c.StartsWith("AUTH_") => 401,
        "FORBIDDEN" => 403,
        var c when c.EndsWith("_EXISTS") || c.EndsWith("_HAS_USERS") || c.EndsWith("_HAS_ROLES") => 409,
        "VALIDATION_ERROR" or "INVALID_SORT_FIELD" => 400,
        "FILE_TOO_LARGE" => 413,
        _ => 422
    };

    private IActionResult Ok(string message) =>
        base.Ok(new { success = true, message });
}

public sealed record ApiResponse<T>(bool Success, string Message, T Data);
public sealed record ApiErrorResponse(bool Success, string Message, IEnumerable<ApiError> Errors);
public sealed record ApiError(string Code, string? Field, string Message);

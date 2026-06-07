using System.Net;
using System.Text.Json;
using BaseTemplate.Domain.Exceptions;

namespace BaseTemplate.Api.Middlewares;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var correlationId = context.Items["X-Correlation-Id"]?.ToString();

        _logger.LogError(exception, "Unhandled exception. CorrelationId: {CorrelationId}", correlationId);

        var (statusCode, code, message) = exception switch
        {
            DomainException de => (HttpStatusCode.UnprocessableEntity, de.Code, de.Message),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "AUTH_UNAUTHORIZED", "Não autorizado."),
            _ => (HttpStatusCode.InternalServerError, "INTERNAL_ERROR",
                  _env.IsDevelopment() ? exception.Message : "Ocorreu um erro interno. Tente novamente.")
        };

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var response = new
        {
            success = false,
            message = message,
            errors = new[] { new { code, field = (string?)null, message } },
            correlationId
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}

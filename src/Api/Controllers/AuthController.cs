using BaseTemplate.Api.Middlewares;
using BaseTemplate.Application.Auth.Commands.Login;
using BaseTemplate.Application.Auth.Commands.Logout;
using BaseTemplate.Application.Auth.Commands.Refresh;
using BaseTemplate.Application.Auth.Commands.Revoke;
using BaseTemplate.Application.Auth.Dtos;
using BaseTemplate.Application.Auth.Queries.GetCurrentUser;
using BaseTemplate.Application.Common.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaseTemplate.Api.Controllers;

public sealed class AuthController : ApiController
{
    private readonly LoginCommandHandler _loginHandler;
    private readonly LogoutCommandHandler _logoutHandler;
    private readonly RefreshTokenCommandHandler _refreshHandler;
    private readonly RevokeTokenCommandHandler _revokeHandler;
    private readonly GetCurrentUserQueryHandler _meHandler;
    private readonly IValidator<LoginCommand> _loginValidator;
    private readonly IValidator<RefreshTokenCommand> _refreshValidator;
    private readonly ICurrentUser _currentUser;

    public AuthController(
        LoginCommandHandler loginHandler,
        LogoutCommandHandler logoutHandler,
        RefreshTokenCommandHandler refreshHandler,
        RevokeTokenCommandHandler revokeHandler,
        GetCurrentUserQueryHandler meHandler,
        IValidator<LoginCommand> loginValidator,
        IValidator<RefreshTokenCommand> refreshValidator,
        ICurrentUser currentUser)
    {
        _loginHandler = loginHandler;
        _logoutHandler = logoutHandler;
        _refreshHandler = refreshHandler;
        _revokeHandler = revokeHandler;
        _meHandler = meHandler;
        _loginValidator = loginValidator;
        _refreshValidator = refreshValidator;
        _currentUser = currentUser;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var command = new LoginCommand(request.Email, request.Password, GetClientIp(), GetUserAgent(), GetCorrelationId());
        var validation = await _loginValidator.ValidateAsync(command, ct);
        if (!validation.IsValid)
            return ValidationProblem(validation);

        var result = await _loginHandler.Handle(command, ct);
        return FromResult(result, data => Ok(data, "Autenticado com sucesso."));
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request, CancellationToken ct)
    {
        var command = new RefreshTokenCommand(request.RefreshToken, GetClientIp());
        var validation = await _refreshValidator.ValidateAsync(command, ct);
        if (!validation.IsValid)
            return ValidationProblem(validation);

        var result = await _refreshHandler.Handle(command, ct);
        return FromResult(result, data => Ok(data, "Token renovado com sucesso."));
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request, CancellationToken ct)
    {
        var userId = _currentUser.Id!.Value;
        var result = await _logoutHandler.Handle(
            new LogoutCommand(request.RefreshToken, userId, GetClientIp(), GetUserAgent(), GetCorrelationId()), ct);
        return FromResult(result);
    }

    [HttpPost("revoke")]
    [Authorize]
    public async Task<IActionResult> Revoke([FromBody] RefreshTokenRequest request, CancellationToken ct)
    {
        var userId = _currentUser.Id!.Value;
        var result = await _revokeHandler.Handle(
            new RevokeTokenCommand(request.RefreshToken, userId, GetClientIp()), ct);
        return FromResult(result);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var result = await _meHandler.Handle(ct);
        return FromResult(result, data => Ok(data));
    }

    private IActionResult ValidationProblem(FluentValidation.Results.ValidationResult validation)
    {
        var errors = validation.Errors
            .Select(e => new ApiError(e.ErrorCode, e.PropertyName, e.ErrorMessage));
        return BadRequest(new ApiErrorResponse(false, "Dados inválidos.", errors));
    }

    private string? GetClientIp() =>
        HttpContext.Connection.RemoteIpAddress?.ToString();

    private string? GetUserAgent() =>
        HttpContext.Request.Headers.UserAgent.FirstOrDefault();

    private string? GetCorrelationId() =>
        HttpContext.Items[CorrelationIdMiddleware.Header] as string;
}

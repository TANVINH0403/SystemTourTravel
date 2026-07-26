using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Application.Features.ConfirmRegisterEmail;
using SystemTourTravel.Modules.Auth.Application.Features.GoogleLogin;
using SystemTourTravel.Modules.Auth.Application.Features.Login;
using SystemTourTravel.Modules.Auth.Application.Features.Logout;
using SystemTourTravel.Modules.Auth.Application.Features.RefreshAccessToken;
using SystemTourTravel.Modules.Auth.Application.Features.Register;
using SystemTourTravel.Modules.Auth.Presentation.Requests.Authentication;

namespace SystemTourTravel.Modules.Auth.Presentation.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(IMediator mediator) : ControllerBase
{
    [HttpGet("version")]
    [ProducesResponseType(typeof(AuthModuleVersionResponse), StatusCodes.Status200OK)]
    public ActionResult<AuthModuleVersionResponse> GetVersion()
    {
        return Ok(new AuthModuleVersionResponse(
            AuthModuleVersion.Module,
            AuthModuleVersion.Version,
            AuthModuleVersion.ReleasedAt,
            AuthModuleVersion.Capabilities));
    }

    [HttpPost("login")]
    [EnableRateLimiting("auth-login")]
    [ProducesResponseType(typeof(AuthTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AuthTokenResponse>> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new LoginCommand(request.Email, request.Password),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "InvalidCredentials" => Unauthorized(result.Error),
                "AccountNotActive" => StatusCode(StatusCodes.Status403Forbidden, result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpPost("google-login")]
    [EnableRateLimiting("auth-login")]
    [ProducesResponseType(typeof(AuthTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AuthTokenResponse>> GoogleLogin(
        GoogleLoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new GoogleLoginCommand(request.IdToken),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "GoogleTokenInvalid" => Unauthorized(result.Error),
                "GoogleEmailNotVerified" => Unauthorized(result.Error),
                "AccountNotActive" => StatusCode(StatusCodes.Status403Forbidden, result.Error),
                "DefaultRoleMissing" => Problem(result.Error.Message, statusCode: StatusCodes.Status500InternalServerError),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpPost("register")]
    [EnableRateLimiting("auth-otp")]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterResponse>> Register(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new RegisterCommand(request.Email, request.Password, request.ConfirmPassword),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "EmailAlreadyExists" => Conflict(result.Error),
                "DefaultRoleMissing" => Problem(result.Error.Message, statusCode: StatusCodes.Status500InternalServerError),
                _ => BadRequest(result.Error)
            };
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPost("register/confirm-email")]
    [EnableRateLimiting("auth-otp")]
    [ProducesResponseType(typeof(ConfirmRegisterEmailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ConfirmRegisterEmailResponse>> ConfirmRegisterEmail(
        ConfirmRegisterEmailRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ConfirmRegisterEmailCommand(request.Email, request.OtpCode),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(AuthTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthTokenResponse>> RefreshToken(
        RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new RefreshAccessTokenCommand(request.RefreshToken),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "RefreshTokenInvalid" => Unauthorized(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Logout(
        LogoutRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new LogoutCommand(request.RefreshToken),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(result.Error);
        }

        return Ok(new { IsSuccess = true });
    }
}

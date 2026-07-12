using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SystemTourTravel.Modules.Auth.Application.Features.ConfirmRegisterEmail;
using SystemTourTravel.Modules.Auth.Application.Features.Register;
using SystemTourTravel.Modules.Auth.Presentation.Requests;

namespace SystemTourTravel.Modules.Auth.Presentation.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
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
            return result.ErrorCode switch
            {
                "EmailAlreadyExists" => Conflict(new { result.ErrorCode, result.ErrorMessage }),
                "DefaultRoleMissing" => Problem(result.ErrorMessage, statusCode: StatusCodes.Status500InternalServerError),
                _ => BadRequest(new { result.ErrorCode, result.ErrorMessage })
            };
        }

        return StatusCode(StatusCodes.Status201Created, result.Registration);
    }

    [HttpPost("register/confirm-email")]
    [ProducesResponseType(typeof(ConfirmRegisterEmailResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ConfirmRegisterEmailResult>> ConfirmRegisterEmail(
        ConfirmRegisterEmailRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ConfirmRegisterEmailCommand(request.Email, request.OtpCode),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(new { result.ErrorCode, result.ErrorMessage });
        }

        return Ok(result);
    }
}

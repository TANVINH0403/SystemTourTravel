using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SystemTourTravel.Modules.User.Application.Features.Profile;
using SystemTourTravel.Modules.User.Application.Profiles;
using SystemTourTravel.Modules.User.Presentation.Requests;

namespace SystemTourTravel.Modules.User.Presentation.Controllers;

[ApiController]
[Route("api/v1/users/me/profile")]
[Authorize(Roles = "CUSTOMER")]
public sealed class ProfileController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(CustomerProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerProfileResponse>> GetMyProfile(
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMyProfileQuery(), cancellationToken);
        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "CurrentUserUnavailable" => Unauthorized(result.Error),
                "ProfileNotFound" => NotFound(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpPut]
    [ProducesResponseType(typeof(CustomerProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(CustomerProfileResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerProfileResponse>> UpdateMyProfile(
        UpdateMyProfileRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdateMyProfileCommand(
                request.FullName,
                request.DateOfBirth,
                request.AvatarUrl,
                request.Gender,
                request.Address,
                request.IdentityNumber),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "CurrentUserUnavailable" => Unauthorized(result.Error),
                "IdentityNumberAlreadyExists" => Conflict(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        var response = result.Value!;
        return response.Created
            ? CreatedAtAction(nameof(GetMyProfile), response.Profile)
            : Ok(response.Profile);
    }
}

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SystemTourTravel.Modules.User.Application.Features.Passengers;
using SystemTourTravel.Modules.User.Application.Passengers;
using SystemTourTravel.Modules.User.Presentation.Requests;

namespace SystemTourTravel.Modules.User.Presentation.Controllers;

[ApiController]
[Route("api/v1/users/me/passengers")]
[Authorize(Roles = "CUSTOMER")]
public sealed class PassengersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedPassengerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedPassengerResponse>> GetPassengers(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(
            new GetPassengersQuery(page, pageSize),
            cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : Unauthorized(result.Error);
    }

    [HttpGet("{passengerId:guid}")]
    [ProducesResponseType(typeof(PassengerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PassengerResponse>> GetPassenger(
        Guid passengerId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new GetPassengerByIdQuery(passengerId),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "CurrentUserUnavailable" => Unauthorized(result.Error),
                "PassengerNotFound" => NotFound(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PassengerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PassengerResponse>> CreatePassenger(
        SavePassengerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreatePassengerCommand(MapInput(request)),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code == "CurrentUserUnavailable"
                ? Unauthorized(result.Error)
                : BadRequest(result.Error);
        }

        return CreatedAtAction(
            nameof(GetPassenger),
            new { passengerId = result.Value!.Id },
            result.Value);
    }

    [HttpPut("{passengerId:guid}")]
    [ProducesResponseType(typeof(PassengerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PassengerResponse>> UpdatePassenger(
        Guid passengerId,
        SavePassengerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdatePassengerCommand(passengerId, MapInput(request)),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "CurrentUserUnavailable" => Unauthorized(result.Error),
                "PassengerNotFound" => NotFound(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpDelete("{passengerId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePassenger(
        Guid passengerId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new DeletePassengerCommand(passengerId),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "CurrentUserUnavailable" => Unauthorized(result.Error),
                "PassengerNotFound" => NotFound(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return NoContent();
    }

    private static PassengerInput MapInput(SavePassengerRequest request)
    {
        return new PassengerInput(
            request.FullName,
            request.DateOfBirth,
            request.Gender,
            request.IdentityNumber,
            request.PhoneNumber,
            request.Relationship);
    }
}

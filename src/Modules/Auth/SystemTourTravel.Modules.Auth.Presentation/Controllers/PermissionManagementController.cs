using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement;
using SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.CreatePermission;
using SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.GetPermission;
using SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.updatePermission;
using SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement.UpdatePermissionStatus;
using SystemTourTravel.Modules.Auth.Presentation.Authorization;
using SystemTourTravel.Modules.Auth.Presentation.Requests.PermissionManagement;

namespace SystemTourTravel.Modules.Auth.Presentation.Controllers;

[ApiController]
[Route("api/v1/auth/permissions")]
[HasPermission(AuthPermissionCodes.ManageRoles)]
public sealed class PermissionManagementController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<PermissionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyCollection<PermissionResponse>>> GetPermissions(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new GetPermissionsQuery(includeInactive), cancellationToken);

        return Ok(result.Value);
    }


    // tao permission
    [HttpPost]
    [ProducesResponseType(typeof(PermissionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PermissionResponse>> CreatePermission(
        CreatePermissionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreatePermissionCommand(request.Code, request.Name, request.Group, request.Description),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "PermissionCodeAlreadyExists" => Conflict(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }


    //cap nhat
    [HttpPut("{permissionId:int}")]
    [ProducesResponseType(typeof(PermissionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PermissionResponse>> UpdatePermission(
        int permissionId,
        UpdatePermissionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdatePermissionCommand(permissionId, request.Name, request.Group, request.Description, request.ExpectedVersion),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "PermissionNotFound" => NotFound(result.Error),
                "ConcurrencyConflict" => Conflict(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpPatch("{permissionId:int}/status")]
    [ProducesResponseType(typeof(PermissionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PermissionResponse>> UpdatePermissionStatus(
        int permissionId,
        UpdatePermissionStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdatePermissionStatusCommand(permissionId, request.IsActive, request.ExpectedVersion),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "PermissionNotFound" => NotFound(result.Error),
                "SystemPermissionStatusProtected" => Conflict(result.Error),
                "ConcurrencyConflict" => Conflict(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }
}

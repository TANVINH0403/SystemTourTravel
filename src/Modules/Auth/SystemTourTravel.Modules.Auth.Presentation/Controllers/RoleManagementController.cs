using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Application.Features.RoleManagement;
using SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.AssignRole;
using SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.CreateRole;
using SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.GetRoles;
using SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.UpdateRole;
using SystemTourTravel.Modules.Auth.Application.Features.RoleManagement.UpdateRoleStatus;
using SystemTourTravel.Modules.Auth.Presentation.Authorization;
using SystemTourTravel.Modules.Auth.Presentation.Requests.RoleManagement;

namespace SystemTourTravel.Modules.Auth.Presentation.Controllers;

[ApiController]
[Route("api/v1/auth/roles")]
[HasPermission(AuthPermissionCodes.ManageRoles)]
public sealed class RoleManagementController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<RoleResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyCollection<RoleResponse>>> GetRoles(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new GetRolesQuery(includeInactive), cancellationToken);

        return Ok(result.Value);
    }

    [HttpPost]
    [ProducesResponseType(typeof(RoleResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RoleResponse>> CreateRole(
        CreateRoleRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreateRoleCommand(request.Code, request.RoleName, request.Description),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "RoleCodeAlreadyExists" => Conflict(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPut("{roleId:int}")]
    [ProducesResponseType(typeof(RoleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RoleResponse>> UpdateRole(
        int roleId,
        UpdateRoleRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdateRoleCommand(roleId, request.RoleName, request.Description, request.ExpectedVersion),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "RoleNotFound" => NotFound(result.Error),
                "ConcurrencyConflict" => Conflict(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpPatch("{roleId:int}/status")]
    [ProducesResponseType(typeof(RoleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RoleResponse>> UpdateRoleStatus(
        int roleId,
        UpdateRoleStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdateRoleStatusCommand(roleId, request.IsActive, request.ExpectedVersion),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "RoleNotFound" => NotFound(result.Error),
                "SystemRoleStatusProtected" => Conflict(result.Error),
                "ConcurrencyConflict" => Conflict(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpPut("{roleId:int}/permissions")]
    [ProducesResponseType(typeof(RoleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RoleResponse>> AssignPermissions(
        int roleId,
        AssignRolePermissionsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new AssignRolePermissionsCommand(roleId, request.PermissionIds, request.ExpectedVersion),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "RoleNotFound" => NotFound(result.Error),
                "PermissionNotFound" => NotFound(result.Error),
                "PermissionInactive" => Conflict(result.Error),
                "ConcurrencyConflict" => Conflict(result.Error),
                _ => BadRequest(result.Error)
            };  
        }

        return Ok(result.Value);
    }
}

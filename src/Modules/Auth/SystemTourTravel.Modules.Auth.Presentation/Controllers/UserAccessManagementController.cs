using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement;
using SystemTourTravel.Modules.Auth.Presentation.Authorization;
using SystemTourTravel.Modules.Auth.Presentation.Requests.UserAccessManagement;

namespace SystemTourTravel.Modules.Auth.Presentation.Controllers;

[ApiController]
[Route("api/v1/auth/users")]
[HasPermission(AuthPermissionCodes.ManageUsers)]
public sealed class UserAccessManagementController(IMediator mediator) : ControllerBase
{
    [HttpPost("staff")]
    [ProducesResponseType(typeof(StaffAccountResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StaffAccountResponse>> CreateStaffAccount(
        CreateStaffAccountRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreateStaffAccountCommand(
                request.Email,
                request.Password,
                request.ConfirmPassword,
                request.PermissionIds),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "EmailAlreadyExists" => Conflict(result.Error),
                "StaffRoleMissing" => NotFound(result.Error),
                "PermissionNotFound" => NotFound(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPut("{userId:guid}/roles")]
    [ProducesResponseType(typeof(UserRolesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserRolesResponse>> AssignRoles(
        Guid userId,
        AssignUserRolesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new AssignUserRolesCommand(userId, request.RoleIds),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "UserNotFound" => NotFound(result.Error),
                "RoleNotFound" => NotFound(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpGet("{userId:guid}/permissions")]
    [ProducesResponseType(typeof(UserPermissionsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserPermissionsResponse>> GetDirectPermissions(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetUserPermissionsQuery(userId), cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "UserNotFound" => NotFound(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpPut("{userId:guid}/permissions")]
    [ProducesResponseType(typeof(UserPermissionsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserPermissionsResponse>> AssignDirectPermissions(
        Guid userId,
        AssignUserPermissionsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new AssignUserPermissionsCommand(userId, request.PermissionIds),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "UserNotFound" => NotFound(result.Error),
                "PermissionNotFound" => NotFound(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }
}

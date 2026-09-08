using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Application.Features;
using SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.AssignUserPermissions;
using SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.AssignUserRoles;
using SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.CreateStaffAccount;
using SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.GetUser;
using SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.GetUser.GetUser;
using SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.GetUser.GetUserById;
using SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.GetUserPermissions;
using SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.UpdateStatusUser;
using SystemTourTravel.Modules.Auth.Domain.Users;
using SystemTourTravel.Modules.Auth.Presentation.Authorization;
using SystemTourTravel.Modules.Auth.Presentation.Requests.UserAccessManagement;

namespace SystemTourTravel.Modules.Auth.Presentation.Controllers;

[ApiController]
[Route("api/v1/auth/users")]
public sealed class UserAccessManagementController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [HasPermission(AuthPermissionCodes.ReadUsers)]
    [ProducesResponseType(typeof(IReadOnlyCollection<AuthUserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyCollection<AuthUserResponse>>> GetUsers(
        [FromQuery] string? search,
        [FromQuery] string? roleCode,
        [FromQuery] UserStatus? status,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetUsersQuery(search, roleCode, status), cancellationToken);

        return Ok(result.Value);
    }

    [HttpGet("{userId:guid}")]
    [HasPermission(AuthPermissionCodes.ReadUsers)]
    [ProducesResponseType(typeof(AuthUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AuthUserResponse>> GetUserById(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetUserByIdQuery(userId), cancellationToken);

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

    [HttpPost("staff")]
    [HasPermission(AuthPermissionCodes.ManageUsers)]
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

    [HttpPut("{userId:guid}/updatestatus")]
    [HasPermission(AuthPermissionCodes.ManageUsers)]
    [ProducesResponseType(typeof(AuthUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AuthUserResponse>> UpdateStatus(
        Guid userId,
        UpdateStatusUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdateStatusCommand(userId, request.Status),
            cancellationToken);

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

    [HttpPut("{userId:guid}/roles")]
    [HasPermission(AuthPermissionCodes.ManageUsers)]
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
    [HasPermission(AuthPermissionCodes.ReadUsers)]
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
    [HasPermission(AuthPermissionCodes.ManageUsers)]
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

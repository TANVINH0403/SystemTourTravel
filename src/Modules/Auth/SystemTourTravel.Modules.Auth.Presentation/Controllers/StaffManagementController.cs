using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.AssignStaffPermissions;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.CreateStaffAccount;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetAssignableStaffPermissions;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetStaffById;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetStaffPermissions;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetStaffs;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.RestoreStaff;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.SoftDeleteStaff;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.UpdateStaffStatus;
using SystemTourTravel.Modules.Auth.Domain.Accounts;
using SystemTourTravel.Modules.Auth.Presentation.Authorization;
using SystemTourTravel.Modules.Auth.Presentation.Requests.StaffManagement;

namespace SystemTourTravel.Modules.Auth.Presentation.Controllers;

[ApiController]
[Route("api/v1/auth/staff")]
[Authorize(Roles = AuthRoleCodes.Admin + "," + AuthRoleCodes.Owner)]
public sealed class StaffManagementController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [HasPermission(AuthPermissionCodes.ReadAccounts)]
    [ProducesResponseType(typeof(PagedStaffResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedStaffResponse>> GetStaffs(
        [FromQuery] string? search,
        [FromQuery] AccountStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(
            new GetStaffsQuery(search, status, page, pageSize),
            cancellationToken);

        return Ok(result.Value);
    }

    [HttpGet("assignable-permissions")]
    [HasPermission(AuthPermissionCodes.ManageAccounts)]
    [ProducesResponseType(typeof(IReadOnlyCollection<AssignableStaffPermissionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyCollection<AssignableStaffPermissionResponse>>> GetAssignablePermissions(
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAssignableStaffPermissionsQuery(), cancellationToken);

        return Ok(result.Value);
    }

    [HttpGet("{staffId:guid}")]
    [HasPermission(AuthPermissionCodes.ReadAccounts)]
    [ProducesResponseType(typeof(StaffResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StaffResponse>> GetStaffById(
        Guid staffId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetStaffByIdQuery(staffId), cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : NotFound(result.Error);
    }

    [HttpDelete("{staffId:guid}")]
    [HasPermission(AuthPermissionCodes.ManageAccounts)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SoftDeleteStaff(
        Guid staffId,
        SoftDeleteStaffRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new SoftDeleteStaffCommand(staffId, request.Reason),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "StaffNotFound" => NotFound(result.Error),
                "StaffAlreadyDeleted" => Conflict(result.Error),
                "StaffDeletionForbidden" or "CurrentAccountUnavailable" or "CannotDeleteSelf"
                    or "TargetAccountIsNotStaff" or "AdminAccountDeletionProtected" =>
                    StatusCode(StatusCodes.Status403Forbidden, result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return NoContent();
    }

    [HttpPost("{staffId:guid}/restore")]
    [HasPermission(AuthPermissionCodes.ManageAccounts)]
    [ProducesResponseType(typeof(StaffResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StaffResponse>> RestoreStaff(
        Guid staffId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RestoreStaffCommand(staffId), cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "StaffNotFound" => NotFound(result.Error),
                "StaffNotDeleted" => Conflict(result.Error),
                "StaffRestoreForbidden" or "TargetAccountIsNotStaff" or "AdminAccountRestoreProtected" =>
                    StatusCode(StatusCodes.Status403Forbidden, result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpPost]
    [HasPermission(AuthPermissionCodes.ManageAccounts)]
    [ProducesResponseType(typeof(StaffAccountResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StaffAccountResponse>> CreateStaff(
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
                "StaffRoleMissing" or "PermissionNotFound" => NotFound(result.Error),
                "PermissionInactive" => Conflict(result.Error),
                "StaffManagementForbidden" => StatusCode(StatusCodes.Status403Forbidden, result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPatch("{staffId:guid}/status")]
    [HasPermission(AuthPermissionCodes.ManageAccounts)]
    [ProducesResponseType(typeof(StaffResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StaffResponse>> UpdateStatus(
        Guid staffId,
        UpdateStaffStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdateStaffStatusCommand(staffId, request.Status, request.ExpectedVersion),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "StaffNotFound" => NotFound(result.Error),
                "TargetAccountIsNotStaff" or "StaffManagementForbidden" =>
                    StatusCode(StatusCodes.Status403Forbidden, result.Error),
                "ConcurrencyConflict" => Conflict(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpGet("{staffId:guid}/permissions")]
    [HasPermission(AuthPermissionCodes.ReadAccounts)]
    [ProducesResponseType(typeof(StaffPermissionsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StaffPermissionsResponse>> GetPermissions(
        Guid staffId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetStaffPermissionsQuery(staffId), cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : NotFound(result.Error);
    }

    [HttpPut("{staffId:guid}/permissions")]
    [HasPermission(AuthPermissionCodes.ManageAccounts)]
    [ProducesResponseType(typeof(StaffPermissionsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StaffPermissionsResponse>> AssignPermissions(
        Guid staffId,
        AssignStaffPermissionsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new AssignStaffPermissionsCommand(staffId, request.PermissionIds, request.ExpectedVersion),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "StaffNotFound" or "PermissionNotFound" => NotFound(result.Error),
                "PermissionInactive" => Conflict(result.Error),
                "ConcurrencyConflict" => Conflict(result.Error),
                "TargetAccountIsNotStaff" or "StaffManagementForbidden" =>
                    StatusCode(StatusCodes.Status403Forbidden, result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }
}

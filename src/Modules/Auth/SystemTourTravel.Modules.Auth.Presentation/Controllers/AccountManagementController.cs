using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.AssignAccountRoles;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.CreateOwnerAccount;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetAccounts;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetAccountById;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.UpdateAccountStatus;
using SystemTourTravel.Modules.Auth.Domain.Users;
using SystemTourTravel.Modules.Auth.Presentation.Authorization;
using SystemTourTravel.Modules.Auth.Presentation.Requests.AccountManagement;

namespace SystemTourTravel.Modules.Auth.Presentation.Controllers;

[ApiController]
[Route("api/v1/auth/users")]
[Authorize(Roles = AuthRoleCodes.Admin)]
public sealed class AccountManagementController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [HasPermission(AuthPermissionCodes.ReadUsers)]
    [ProducesResponseType(typeof(IReadOnlyCollection<AccountResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyCollection<AccountResponse>>> GetAccounts(
        [FromQuery] string? search,
        [FromQuery] string? roleCode,
        [FromQuery] UserStatus? status,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAccountsQuery(search, roleCode, status), cancellationToken);

        return Ok(result.Value);
    }

    [HttpGet("{userId:guid}")]
    [HasPermission(AuthPermissionCodes.ReadUsers)]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountResponse>> GetAccountById(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAccountByIdQuery(userId), cancellationToken);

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

    [HttpPost("owner")]
    [HasPermission(AuthPermissionCodes.ManageUsers)]
    [ProducesResponseType(typeof(OwnerAccountResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OwnerAccountResponse>> CreateOwnerAccount(
        CreateOwnerAccountRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreateOwnerAccountCommand(
                request.Email,
                request.Password,
                request.ConfirmPassword),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "EmailAlreadyExists" => Conflict(result.Error),
                "OwnerRoleMissing" => NotFound(result.Error),
                "OnlyAdminCanCreateOwner" => StatusCode(StatusCodes.Status403Forbidden, result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPut("{userId:guid}/updatestatus")]
    [HasPermission(AuthPermissionCodes.ManageUsers)]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountResponse>> UpdateAccountStatus(
        Guid userId,
        UpdateAccountStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdateAccountStatusCommand(userId, request.Status),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "UserNotFound" => NotFound(result.Error),
                "OnlyAdminCanManageUsers" or "CannotManageSelf" or "AdminAccountStatusProtected" =>
                    StatusCode(StatusCodes.Status403Forbidden, result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpPut("{userId:guid}/roles")]
    [HasPermission(AuthPermissionCodes.ManageUsers)]
    [ProducesResponseType(typeof(AccountRolesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountRolesResponse>> AssignAccountRoles(
        Guid userId,
        AssignAccountRolesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new AssignAccountRolesCommand(userId, request.RoleIds),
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

}

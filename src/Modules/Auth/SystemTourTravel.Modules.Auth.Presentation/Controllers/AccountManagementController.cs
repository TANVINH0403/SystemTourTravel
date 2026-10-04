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
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.RestoreAccount;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.SoftDeleteAccount;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.UpdateAccountStatus;
using SystemTourTravel.Modules.Auth.Domain.Accounts;
using SystemTourTravel.Modules.Auth.Presentation.Authorization;
using SystemTourTravel.Modules.Auth.Presentation.Requests.AccountManagement;

namespace SystemTourTravel.Modules.Auth.Presentation.Controllers;

[ApiController]
[Route("api/v1/auth/accounts")]
[Authorize(Roles = AuthRoleCodes.Admin)]
public sealed class AccountManagementController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [HasPermission(AuthPermissionCodes.ReadAccounts)]
    [ProducesResponseType(typeof(PagedAccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedAccountResponse>> GetAccounts(
        [FromQuery] string? search,
        [FromQuery] string? roleCode,
        [FromQuery] AccountStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(
            new GetAccountsQuery(search, roleCode, status, page, pageSize),
            cancellationToken);

        return Ok(result.Value);
    }

    [HttpGet("{accountId:guid}")]
    [HasPermission(AuthPermissionCodes.ReadAccounts)]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountResponse>> GetAccountById(
        Guid accountId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAccountByIdQuery(accountId), cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "AccountNotFound" => NotFound(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpDelete("{accountId:guid}")]
    [HasPermission(AuthPermissionCodes.ManageAccounts)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SoftDeleteAccount(
        Guid accountId,
        SoftDeleteAccountRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new SoftDeleteAccountCommand(accountId, request.Reason),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "AccountNotFound" => NotFound(result.Error),
                "AccountAlreadyDeleted" => Conflict(result.Error),
                "AccountDeletionForbidden" or "CurrentAccountUnavailable" or "CannotDeleteSelf"
                    or "AdminAccountDeletionProtected" => StatusCode(StatusCodes.Status403Forbidden, result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return NoContent();
    }

    [HttpPost("{accountId:guid}/restore")]
    [HasPermission(AuthPermissionCodes.ManageAccounts)]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccountResponse>> RestoreAccount(
        Guid accountId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RestoreAccountCommand(accountId), cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "AccountNotFound" => NotFound(result.Error),
                "AccountNotDeleted" => Conflict(result.Error),
                "AccountRestoreForbidden" or "AdminAccountRestoreProtected" =>
                    StatusCode(StatusCodes.Status403Forbidden, result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpPost("owners")]
    [HasPermission(AuthPermissionCodes.ManageAccounts)]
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

    [HttpPatch("{accountId:guid}/status")]
    [HasPermission(AuthPermissionCodes.ManageAccounts)]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccountResponse>> UpdateAccountStatus(
        Guid accountId,
        UpdateAccountStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdateAccountStatusCommand(accountId, request.Status, request.ExpectedVersion),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "AccountNotFound" => NotFound(result.Error),
                "OnlyAdminCanManageAccounts" or "CannotManageSelf" or "AdminAccountStatusProtected" =>
                    StatusCode(StatusCodes.Status403Forbidden, result.Error),
                "ConcurrencyConflict" => Conflict(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

    [HttpPut("{accountId:guid}/roles")]
    [HasPermission(AuthPermissionCodes.ManageAccounts)]
    [ProducesResponseType(typeof(AccountRolesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccountRolesResponse>> AssignAccountRoles(
        Guid accountId,
        AssignAccountRolesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new AssignAccountRolesCommand(accountId, request.RoleIds, request.ExpectedVersion),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error?.Code switch
            {
                "AccountNotFound" => NotFound(result.Error),
                "RoleNotFound" => NotFound(result.Error),
                "RoleInactive" => Conflict(result.Error),
                "ConcurrencyConflict" => Conflict(result.Error),
                _ => BadRequest(result.Error)
            };
        }

        return Ok(result.Value);
    }

}

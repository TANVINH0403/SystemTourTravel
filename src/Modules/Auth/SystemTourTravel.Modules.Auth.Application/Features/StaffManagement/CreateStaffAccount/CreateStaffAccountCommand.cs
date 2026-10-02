using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.CreateStaffAccount;

public sealed record CreateStaffAccountCommand(
    string Email,
    string Password,
    string ConfirmPassword,
    IReadOnlyCollection<int> PermissionIds) : IRequest<Result<StaffAccountResponse>>;

public sealed record StaffAccountResponse(
    Guid AccountId,
    string Email,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<int> DirectPermissionIds,
    IReadOnlyCollection<string> DirectPermissions,
    IReadOnlyCollection<string> EffectivePermissions);

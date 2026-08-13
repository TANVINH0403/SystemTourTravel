using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.CreateStaffAccount;

public sealed record CreateStaffAccountCommand(
    string Email,
    string Password,
    string ConfirmPassword,
    IReadOnlyCollection<int> PermissionIds) : IRequest<Result<StaffAccountResponse>>;

using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.CreateOwnerAccount;

public sealed record CreateOwnerAccountCommand(
    string Email,
    string Password,
    string ConfirmPassword) : IRequest<Result<OwnerAccountResponse>>;

public sealed record OwnerAccountResponse(
    Guid AccountId,
    string Email,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<string> EffectivePermissions);

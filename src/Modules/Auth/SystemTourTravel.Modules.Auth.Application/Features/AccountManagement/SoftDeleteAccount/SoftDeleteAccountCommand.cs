using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.SoftDeleteAccount;

public sealed record SoftDeleteAccountCommand(
    Guid AccountId,
    string Reason) : IRequest<Result>;

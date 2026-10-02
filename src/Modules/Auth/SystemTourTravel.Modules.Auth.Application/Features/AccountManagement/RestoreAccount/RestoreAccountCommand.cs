using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.RestoreAccount;

public sealed record RestoreAccountCommand(Guid AccountId) : IRequest<Result<AccountResponse>>;

using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;

namespace SystemTourTravel.Modules.Auth.Application.Features.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<Result<AuthTokenResponse>>;

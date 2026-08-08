using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;

namespace SystemTourTravel.Modules.Auth.Application.Features.GoogleLogin;

public sealed record GoogleLoginCommand(string IdToken) : IRequest<Result<AuthTokenResponse>>;

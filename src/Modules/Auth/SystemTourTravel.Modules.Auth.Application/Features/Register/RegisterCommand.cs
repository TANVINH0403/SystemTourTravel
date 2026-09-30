using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.Register;

public sealed record RegisterCommand(
    string Email,
    string UserName,
    string Password,
    string ConfirmPassword) : IRequest<Result<RegisterResponse>>;

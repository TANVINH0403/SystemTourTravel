using MediatR;

namespace SystemTourTravel.Modules.Auth.Application.Features.Register;

public sealed record RegisterCommand(
    string Email,
    string Password,
    string ConfirmPassword) : IRequest<RegisterResult>;

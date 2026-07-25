using MediatR;

namespace SystemTourTravel.Modules.Auth.Application.Features.ConfirmRegisterEmail;

public sealed record ConfirmRegisterEmailCommand(
    string Email,
    string OtpCode) : IRequest<ConfirmRegisterEmailResult>;

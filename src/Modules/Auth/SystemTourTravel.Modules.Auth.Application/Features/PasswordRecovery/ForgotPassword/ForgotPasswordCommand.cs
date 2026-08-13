using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ForgotPassword;

public sealed record ForgotPasswordCommand(string Email) : IRequest<Result<OtpResponse>>;

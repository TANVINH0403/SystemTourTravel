using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ResetPassword;

public sealed record ResetPasswordCommand(
    string Email,
    string OtpCode,
    string NewPassword,
    string ConfirmPassword) : IRequest<Result>;

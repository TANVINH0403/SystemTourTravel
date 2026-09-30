using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ResendRegisterOtp;

public sealed record ResendRegisterOtpCommand(string Email) : IRequest<Result<OtpResponse>>;

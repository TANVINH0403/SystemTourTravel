using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ChangePassword;

public sealed record ChangePasswordCommand(
    Guid AccountId,
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword) : IRequest<Result>;

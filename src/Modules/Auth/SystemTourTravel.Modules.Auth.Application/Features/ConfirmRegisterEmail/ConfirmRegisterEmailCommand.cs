using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.ConfirmRegisterEmail;

public sealed record ConfirmRegisterEmailCommand(
    string Email,
    string OtpCode) : IRequest<Result<ConfirmRegisterEmailResponse>>;

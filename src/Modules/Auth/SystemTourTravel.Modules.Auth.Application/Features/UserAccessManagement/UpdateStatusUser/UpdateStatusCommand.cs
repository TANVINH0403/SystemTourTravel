using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.GetUser;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.UpdateStatusUser
{
    public sealed record UpdateStatusCommand(Guid UserId, string Status) 
        : IRequest<Result<AuthUserResponse>>;
}

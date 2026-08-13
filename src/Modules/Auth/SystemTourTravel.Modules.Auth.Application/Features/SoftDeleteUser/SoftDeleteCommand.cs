using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.SoftDeleteUser
{
    public sealed record SoftDeleteCommand(Guid UserId, string Status) 
        : IRequest<Result<SoftDeleteResponse>>;
}

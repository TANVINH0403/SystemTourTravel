using SystemTourTravel.Modules.User.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.User.Application.Abstractions.Profiles;
using SystemTourTravel.Modules.User.Application.Profiles;

namespace SystemTourTravel.Modules.User.Application.Features.Profile;

public sealed record GetMyProfileQuery : IRequest<Result<CustomerProfileResponse>>;

public sealed class GetMyProfileQueryHandler(
    ICurrentUserContext currentUserContext,
    ICustomerProfileReadService profileReadService)
    : IRequestHandler<GetMyProfileQuery, Result<CustomerProfileResponse>>
{
    public async Task<Result<CustomerProfileResponse>> Handle(
        GetMyProfileQuery request,
        CancellationToken cancellationToken)
    {
        if (currentUserContext.AccountId is not { } userId)
        {
            return Result<CustomerProfileResponse>.Failure(
                "CurrentUserUnavailable",
                "The current authenticated user is unavailable.");
        }

        var profile = await profileReadService.GetByUserIdAsync(userId, cancellationToken);
        return profile is null
            ? Result<CustomerProfileResponse>.Failure("ProfileNotFound", "Customer profile was not found.")
            : Result<CustomerProfileResponse>.Success(profile);
    }
}

using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetStaffById;

public sealed class GetStaffByIdQueryHandler(IStaffReadService staffReadService)
    : IRequestHandler<GetStaffByIdQuery, Result<StaffResponse>>
{
    public async Task<Result<StaffResponse>> Handle(
        GetStaffByIdQuery query,
        CancellationToken cancellationToken)
    {
        var staff = await staffReadService.GetStaffByIdAsync(query.StaffId, cancellationToken);

        return staff is null
            ? Result<StaffResponse>.Failure("StaffNotFound", "Staff account was not found.")
            : Result<StaffResponse>.Success(staff);
    }
}

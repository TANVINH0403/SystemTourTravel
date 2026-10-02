using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetStaffs;

public sealed class GetStaffsQueryHandler(IStaffReadService staffReadService)
    : IRequestHandler<GetStaffsQuery, Result<PagedStaffResponse>>
{
    public async Task<Result<PagedStaffResponse>> Handle(
        GetStaffsQuery query,
        CancellationToken cancellationToken)
    {
        var response = await staffReadService.GetStaffsAsync(
            query.Search,
            query.Status,
            query.Page,
            query.PageSize,
            cancellationToken);

        return Result<PagedStaffResponse>.Success(response);
    }
}

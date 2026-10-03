using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetStaffs;

public sealed record GetStaffsQuery(
    string? Search,
    AccountStatus? Status,
    int Page,
    int PageSize) : IRequest<Result<PagedStaffResponse>>;

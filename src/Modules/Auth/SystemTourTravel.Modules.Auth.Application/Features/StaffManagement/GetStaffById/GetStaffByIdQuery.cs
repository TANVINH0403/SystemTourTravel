
namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetStaffById;

public sealed record GetStaffByIdQuery(Guid StaffId) : IRequest<Result<StaffResponse>>;

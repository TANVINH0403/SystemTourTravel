
namespace SystemTourTravel.Modules.Auth.Application.Features.Logout;

public sealed record LogoutCommand(string RefreshToken) : IRequest<Result>;

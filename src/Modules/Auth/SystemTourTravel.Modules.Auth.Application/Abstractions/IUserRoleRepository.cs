using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions;

public interface IUserRoleRepository
{
    void Add(UserRole userRole);
}

using SystemTourTravel.Modules.Auth.Application.Abstractions;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Passwords;

public sealed class BcryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }
}

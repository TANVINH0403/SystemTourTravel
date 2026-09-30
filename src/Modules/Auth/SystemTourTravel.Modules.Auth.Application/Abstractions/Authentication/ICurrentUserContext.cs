namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;

public interface ICurrentUserContext
{
    Guid? UserId { get; }

    IReadOnlyCollection<string> Roles { get; }

    bool IsInRole(string roleCode);
}

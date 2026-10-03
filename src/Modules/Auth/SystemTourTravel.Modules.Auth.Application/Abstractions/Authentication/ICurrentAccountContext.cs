namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;

public interface ICurrentAccountContext
{
    Guid? AccountId { get; }

    IReadOnlyCollection<string> Roles { get; }

    bool IsInRole(string roleCode);
}

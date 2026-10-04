namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetAccounts;

public sealed record AccountListItemResponse(
    Guid AccountId,
    string Email,
    bool EmailVerified,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyCollection<string> Roles,
    int Version = 0);

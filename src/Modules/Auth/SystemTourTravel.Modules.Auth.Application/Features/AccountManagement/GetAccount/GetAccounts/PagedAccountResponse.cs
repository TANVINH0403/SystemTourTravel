namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetAccounts;

public sealed record PagedAccountResponse(
    int Page,
    int PageSize,
    int TotalCount,
    IReadOnlyCollection<AccountListItemResponse> Items);

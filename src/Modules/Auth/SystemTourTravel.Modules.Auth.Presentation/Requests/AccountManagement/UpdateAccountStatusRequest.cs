using System.Text.Json.Serialization;
using SystemTourTravel.Modules.Auth.Domain.Accounts;
using SystemTourTravel.Modules.Auth.Presentation.Serialization;

namespace SystemTourTravel.Modules.Auth.Presentation.Requests.AccountManagement;

public sealed record UpdateAccountStatusRequest(
    [property: JsonConverter(typeof(AccountStatusJsonConverter))]
    AccountStatus Status,
    int? ExpectedVersion);

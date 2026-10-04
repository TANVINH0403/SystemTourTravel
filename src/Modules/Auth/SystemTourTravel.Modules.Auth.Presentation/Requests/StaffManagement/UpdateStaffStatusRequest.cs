using System.Text.Json.Serialization;
using SystemTourTravel.Modules.Auth.Domain.Accounts;
using SystemTourTravel.Modules.Auth.Presentation.Serialization;

namespace SystemTourTravel.Modules.Auth.Presentation.Requests.StaffManagement;

public sealed record UpdateStaffStatusRequest(
    [property: JsonConverter(typeof(AccountStatusJsonConverter))]
    AccountStatus Status,
    int? ExpectedVersion);

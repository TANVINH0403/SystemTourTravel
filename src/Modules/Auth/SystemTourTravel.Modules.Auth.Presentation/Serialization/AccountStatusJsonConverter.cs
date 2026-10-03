using System.Text.Json;
using System.Text.Json.Serialization;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Presentation.Serialization;

public sealed class AccountStatusJsonConverter : JsonConverter<AccountStatus>
{
    public override AccountStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException("Account status must be a string.");
        }

        var value = reader.GetString();
        var statusName = Enum.GetNames<AccountStatus>()
            .FirstOrDefault(name => string.Equals(name, value, StringComparison.OrdinalIgnoreCase));

        if (statusName is null)
        {
            throw new JsonException("Account status is invalid.");
        }

        return Enum.Parse<AccountStatus>(statusName);
    }

    public override void Write(
        Utf8JsonWriter writer,
        AccountStatus value,
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}

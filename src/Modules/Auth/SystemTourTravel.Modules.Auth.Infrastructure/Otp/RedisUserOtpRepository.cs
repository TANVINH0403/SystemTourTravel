using System.Text.Json;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Domain.Users;
using SystemTourTravel.Modules.Auth.Infrastructure.HealthChecks;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Otp;

public sealed class RedisUserOtpRepository(
    IConnectionMultiplexer connectionMultiplexer,
    IOptions<RedisOptions> options) : IUserOtpRepository
{
    private const string RegisterPurpose = "REGISTER";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IDatabase _database = connectionMultiplexer.GetDatabase();
    private readonly RedisOptions _options = options.Value;

    public async Task<UserOtp?> GetLatestUnusedRegisterOtpByEmailAsync(
        string email,
        CancellationToken cancellationToken)
    {
        var value = await _database.StringGetAsync(GetRegisterOtpKey(email));

        if (value.IsNullOrEmpty)
        {
            return null;
        }

        var payload = JsonSerializer.Deserialize<RedisUserOtpPayload>(value!, JsonOptions);

        if (payload is null || payload.UsedAt is not null)
        {
            return null;
        }

        return UserOtp.Restore(
            payload.Id,
            payload.UserId,
            payload.Purpose,
            payload.Email,
            payload.CodeHash,
            payload.ExpiresAt,
            payload.UsedAt,
            payload.AttemptCount,
            payload.CreatedAt);
    }

    public async Task AddAsync(UserOtp userOtp, CancellationToken cancellationToken)
    {
        var ttl = userOtp.ExpiresAt - DateTime.UtcNow;

        if (ttl <= TimeSpan.Zero)
        {
            return;
        }

        await SaveAsync(userOtp, ttl);
    }

    public async Task IncreaseAttemptAsync(UserOtp userOtp, CancellationToken cancellationToken)
    {
        userOtp.IncreaseAttempt();

        var ttl = userOtp.ExpiresAt - DateTime.UtcNow;

        if (ttl <= TimeSpan.Zero)
        {
            await _database.KeyDeleteAsync(GetRegisterOtpKey(userOtp.Email));
            return;
        }

        await SaveAsync(userOtp, ttl);
    }

    public async Task MarkUsedAsync(UserOtp userOtp, DateTime utcNow, CancellationToken cancellationToken)
    {
        userOtp.MarkUsed(utcNow);
        await _database.KeyDeleteAsync(GetRegisterOtpKey(userOtp.Email));
    }

    private Task<bool> SaveAsync(UserOtp userOtp, TimeSpan ttl)
    {
        var payload = new RedisUserOtpPayload(
            userOtp.Id,
            userOtp.UserId,
            userOtp.Purpose,
            userOtp.Email,
            userOtp.CodeHash,
            userOtp.ExpiresAt,
            userOtp.UsedAt,
            userOtp.AttemptCount,
            userOtp.CreatedAt);

        return _database.StringSetAsync(
            GetRegisterOtpKey(userOtp.Email),
            JsonSerializer.Serialize(payload, JsonOptions),
            ttl);
    }

    private string GetRegisterOtpKey(string email)
    {
        return $"{_options.KeyPrefix}:otp:register:{email.Trim().ToLowerInvariant()}";
    }

    private sealed record RedisUserOtpPayload(
        Guid Id,
        Guid? UserId,
        string Purpose,
        string Email,
        string CodeHash,
        DateTime ExpiresAt,
        DateTime? UsedAt,
        int AttemptCount,
        DateTime CreatedAt);
}

using System.Text.Json;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Domain.Accounts;
using SystemTourTravel.Modules.Auth.Infrastructure.HealthChecks;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Otp;

public sealed class RedisAccountOtpRepository(
    IConnectionMultiplexer connectionMultiplexer,
    IOptions<RedisOptions> options) : IAccountOtpRepository
{
    private const string IncreaseAttemptScript = """
        local raw = redis.call('GET', KEYS[1])
        if not raw then return 0 end
        local payload = cjson.decode(raw)
        if payload.id ~= ARGV[1] then return 0 end
        local ttl = redis.call('PTTL', KEYS[1])
        if ttl <= 0 then return 0 end
        payload.attemptCount = payload.attemptCount + 1
        redis.call('PSETEX', KEYS[1], ttl, cjson.encode(payload))
        return 1
        """;

    private const string ConsumeScript = """
        local raw = redis.call('GET', KEYS[1])
        if not raw then return 0 end
        local payload = cjson.decode(raw)
        if payload.id ~= ARGV[1] or payload.codeHash ~= ARGV[2] then return 0 end
        return redis.call('DEL', KEYS[1])
        """;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IDatabase _database = connectionMultiplexer.GetDatabase();
    private readonly RedisOptions _options = options.Value;

    public async Task<AccountOtp?> GetLatestUnusedRegisterOtpByEmailAsync(
        string email,
        CancellationToken cancellationToken)
    {
        return await GetLatestUnusedOtpByEmailAndPurposeAsync(email, AccountOtpPurposes.Register);
    }

    public async Task<AccountOtp?> GetLatestUnusedResetPasswordOtpByEmailAsync(
        string email,
        CancellationToken cancellationToken)
    {
        return await GetLatestUnusedOtpByEmailAndPurposeAsync(email, AccountOtpPurposes.ResetPassword);
    }

    private async Task<AccountOtp?> GetLatestUnusedOtpByEmailAndPurposeAsync(
        string email,
        string purpose)
    {
        var value = await _database.StringGetAsync(GetOtpKey(email, purpose));

        if (value.IsNullOrEmpty)
        {
            return null;
        }

        var payload = JsonSerializer.Deserialize<RedisAccountOtpPayload>(value!, JsonOptions);

        if (payload is null || payload.UsedAt is not null)
        {
            return null;
        }

        return AccountOtp.Restore(
            payload.Id,
            payload.AccountId,
            payload.Purpose,
            payload.Email,
            payload.CodeHash,
            payload.ExpiresAt,
            payload.UsedAt,
            payload.AttemptCount,
            payload.CreatedAt);
    }

    public async Task AddAsync(AccountOtp accountOtp, CancellationToken cancellationToken)
    {
        var ttl = accountOtp.ExpiresAt - DateTime.UtcNow;

        if (ttl <= TimeSpan.Zero)
        {
            return;
        }

        await SaveAsync(accountOtp, ttl);
    }

    public async Task IncreaseAttemptAsync(AccountOtp accountOtp, CancellationToken cancellationToken)
    {
        await _database.ScriptEvaluateAsync(
            IncreaseAttemptScript,
            [GetOtpKey(accountOtp.Email, accountOtp.Purpose)],
            [accountOtp.Id.ToString("D")]);
    }

    public async Task<bool> TryConsumeAsync(AccountOtp accountOtp, DateTime utcNow, CancellationToken cancellationToken)
    {
        var result = await _database.ScriptEvaluateAsync(
            ConsumeScript,
            [GetOtpKey(accountOtp.Email, accountOtp.Purpose)],
            [accountOtp.Id.ToString("D"), accountOtp.CodeHash]);

        return (long)result == 1;
    }

    public async Task RevokeAllAsync(
        Guid accountId,
        string email,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        await Task.WhenAll(
            _database.KeyDeleteAsync(GetOtpKey(email, AccountOtpPurposes.Register)),
            _database.KeyDeleteAsync(GetOtpKey(email, AccountOtpPurposes.ResetPassword)));
    }

    private Task<bool> SaveAsync(AccountOtp accountOtp, TimeSpan ttl)
    {
        var payload = new RedisAccountOtpPayload(
            accountOtp.Id,
            accountOtp.AccountId,
            accountOtp.Purpose,
            accountOtp.Email,
            accountOtp.CodeHash,
            accountOtp.ExpiresAt,
            accountOtp.UsedAt,
            accountOtp.AttemptCount,
            accountOtp.CreatedAt);

        return _database.StringSetAsync(
            GetOtpKey(accountOtp.Email, accountOtp.Purpose),
            JsonSerializer.Serialize(payload, JsonOptions),
            ttl);
    }

    private string GetOtpKey(string email, string purpose)
    {
        return $"{_options.KeyPrefix}:otp:{purpose.Trim().ToLowerInvariant()}:{email.Trim().ToLowerInvariant()}";
    }

    private sealed record RedisAccountOtpPayload(
        Guid Id,
        Guid? AccountId,
        string Purpose,
        string Email,
        string CodeHash,
        DateTime ExpiresAt,
        DateTime? UsedAt,
        int AttemptCount,
        DateTime CreatedAt);
}

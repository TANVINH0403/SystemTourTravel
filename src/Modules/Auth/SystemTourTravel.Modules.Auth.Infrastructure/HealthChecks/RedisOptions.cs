namespace SystemTourTravel.Modules.Auth.Infrastructure.HealthChecks;

public sealed class RedisOptions
{
    public const string SectionName = "Redis";

    public bool Enabled { get; init; }

    public string? ConnectionString { get; init; }

    public string Host { get; init; } = "localhost";

    public int Port { get; init; } = 6379;

    public string KeyPrefix { get; init; } = "system-tour-travel";

    public int TimeoutSeconds { get; init; } = 3;
}

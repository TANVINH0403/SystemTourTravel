using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;
using SystemTourTravel.BuildingBlocks.Validation;
using SystemTourTravel.Modules.Auth.Application.Features.Register;
using SystemTourTravel.Modules.Auth.Infrastructure.Authentication;
using SystemTourTravel.Modules.Auth.Infrastructure.Authorization;
using SystemTourTravel.Modules.Auth.Infrastructure.Emails;
using SystemTourTravel.Modules.Auth.Infrastructure.HealthChecks;
using SystemTourTravel.Modules.Auth.Infrastructure.Monitoring;
using SystemTourTravel.Modules.Auth.Infrastructure.Otp;
using SystemTourTravel.Modules.Auth.Infrastructure.Passwords;
using SystemTourTravel.Modules.Auth.Infrastructure.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Notifications;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.AccessControl;
using SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.Authentication;
using SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.Otp;
using SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.Users;

namespace SystemTourTravel.Modules.Auth.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAuthModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<AuthDbContext>(options => options.UseSqlServer(connectionString));
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<SmtpEmailOptions>(configuration.GetSection(SmtpEmailOptions.SectionName));
        services.Configure<GoogleAuthOptions>(configuration.GetSection(GoogleAuthOptions.SectionName));
        services.Configure<RedisOptions>(configuration.GetSection(RedisOptions.SectionName));
        var redisOptions = configuration.GetSection(RedisOptions.SectionName).Get<RedisOptions>()
            ?? new RedisOptions();

        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException("JWT settings are not configured.");

        if (string.IsNullOrWhiteSpace(jwtOptions.Issuer))
        {
            throw new InvalidOperationException("JWT issuer is not configured.");
        }

        if (string.IsNullOrWhiteSpace(jwtOptions.Audience))
        {
            throw new InvalidOperationException("JWT audience is not configured.");
        }

        if (string.IsNullOrWhiteSpace(jwtOptions.SecretKey) || jwtOptions.SecretKey.Length < 32)
        {
            throw new InvalidOperationException("JWT secret key must be at least 32 characters.");
        }

        if (jwtOptions.AccessTokenExpirationMinutes <= 0)
        {
            throw new InvalidOperationException("JWT access token expiration must be greater than zero.");
        }

        if (jwtOptions.RefreshTokenExpirationDays <= 0)
        {
            throw new InvalidOperationException("Refresh token expiration must be greater than zero.");
        }

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey));

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = signingKey,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<AuthDbContext>());
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();
        services.AddScoped<IUserPermissionRepository, UserPermissionRepository>();
        if (redisOptions.Enabled)
        {
            ValidateRedisOptions(redisOptions);
            services.AddSingleton<IConnectionMultiplexer>(
                _ => ConnectionMultiplexer.Connect(RedisConnectionConfiguration.Create(redisOptions)));
            services.AddScoped<IUserOtpRepository, RedisUserOtpRepository>();
        }
        else
        {
            services.AddScoped<IUserOtpRepository, UserOtpRepository>();
        }
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IExternalLoginRepository, ExternalLoginRepository>();
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IRefreshTokenGenerator, RefreshTokenGenerator>();
        services.AddScoped<IGoogleIdentityVerifier, GoogleIdentityVerifier>();
        services.AddScoped<IAuthMonitoringService, LoggingAuthMonitoringService>();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddScoped<IOtpCodeGenerator, NumericOtpCodeGenerator>();
        services.AddScoped<IOtpHasher, Sha256OtpHasher>();
        services.AddScoped<LoggingSmsOtpSender>();
        services.AddScoped<ISmsOtpSender, RetryingSmsOtpSender>();

        var smtpEmailOptions = configuration.GetSection(SmtpEmailOptions.SectionName).Get<SmtpEmailOptions>()
            ?? new SmtpEmailOptions();

        if (smtpEmailOptions.Enabled)
        {
            ValidateSmtpEmailOptions(smtpEmailOptions);
            services.AddScoped<IEmailVerificationSender, SmtpEmailVerificationSender>();
        }
        else
        {
            services.AddScoped<IEmailVerificationSender, LoggingEmailVerificationSender>();
        }

        services.AddMediatR(configuration =>
            configuration.RegisterServicesFromAssembly(typeof(RegisterCommand).Assembly));

        services.AddValidatorsFromAssembly(typeof(RegisterCommand).Assembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services
            .AddHealthChecks()
            .AddCheck<SmtpHealthCheck>("smtp")
            .AddCheck<RedisTcpHealthCheck>("redis");

        return services;
    }

    private static void ValidateSmtpEmailOptions(SmtpEmailOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.Host))
        {
            throw new InvalidOperationException("SMTP host is not configured.");
        }

        if (options.Port <= 0)
        {
            throw new InvalidOperationException("SMTP port must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(options.FromEmail))
        {
            throw new InvalidOperationException("SMTP from email is not configured.");
        }

        if (options.TimeoutSeconds <= 0)
        {
            throw new InvalidOperationException("SMTP timeout must be greater than zero.");
        }
    }

    private static void ValidateRedisOptions(RedisOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            if (string.IsNullOrWhiteSpace(options.Host))
            {
                throw new InvalidOperationException("Redis host is not configured.");
            }

            if (options.Port <= 0)
            {
                throw new InvalidOperationException("Redis port must be greater than zero.");
            }
        }

        if (string.IsNullOrWhiteSpace(options.KeyPrefix))
        {
            throw new InvalidOperationException("Redis key prefix is not configured.");
        }

        if (options.TimeoutSeconds <= 0)
        {
            throw new InvalidOperationException("Redis timeout must be greater than zero.");
        }
    }
}

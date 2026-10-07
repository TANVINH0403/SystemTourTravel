using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Quartz;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.BuildingBlocks.Validation;
using SystemTourTravel.Modules.Auth.Application.Features.Register;
using SystemTourTravel.Modules.Auth.Infrastructure;
using SystemTourTravel.Modules.Auth.Presentation.Controllers;
using SystemTourTravel.Modules.User.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.User.Infrastructure;
using SystemTourTravel.Modules.User.Infrastructure.Persistence;
using SystemTourTravel.Modules.User.Domain.Passengers;
using SystemTourTravel.Modules.User.Domain.Profiles;
using SystemTourTravel.Modules.User.Presentation.Controllers;
using Xunit;
using UserPresentation = SystemTourTravel.Modules.User.Presentation.DependencyInjection;

namespace SystemTourTravel.Modules.User.Tests;

public sealed class UserModuleHostTests(UserApiFactory factory) : IClassFixture<UserApiFactory>
{
    [Fact]
    public async Task Real_host_resolves_modules_and_exposes_user_endpoints()
    {
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live")).StatusCode);

        using var scope = factory.Services.CreateScope();
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<UserDbContext>();
        Assert.Equal("Microsoft.EntityFrameworkCore.SqlServer", context.Database.ProviderName);
        Assert.Contains(context.Model.GetEntityTypes(), entity => entity.ClrType == typeof(CustomerProfile));
        Assert.Contains(context.Model.GetEntityTypes(), entity => entity.ClrType == typeof(Passenger));
        Assert.Null(services.GetRequiredService<ICurrentUserContext>().AccountId);
        Assert.IsType<RegisterCommandHandler>(services.GetRequiredService<IRequestHandler<RegisterCommand, Result<RegisterResponse>>>());
        Assert.Contains(services.GetServices<IValidator<RegisterCommand>>(), validator => validator is RegisterCommandValidator);

        var parts = services.GetRequiredService<ApplicationPartManager>();
        Assert.Contains(parts.ApplicationParts.OfType<AssemblyPart>(), part => part.Assembly == typeof(UserPresentation).Assembly);
        var controllers = new ControllerFeature();
        parts.PopulateFeature(controllers);
        Assert.Contains(controllers.Controllers, controller => controller.AsType() == typeof(AuthController));
        Assert.Contains(controllers.Controllers, controller => controller.AsType() == typeof(ProfileController));
        Assert.Contains(controllers.Controllers, controller => controller.AsType() == typeof(PassengersController));

        using var swagger = JsonDocument.Parse(await client.GetStringAsync("/swagger/v1/swagger.json"));
        var paths = swagger.RootElement.GetProperty("paths").EnumerateObject().Select(property => property.Name).ToArray();
        Assert.Contains(paths, path => path.StartsWith("/api/v1/auth/", StringComparison.Ordinal));
        Assert.Contains("/api/v1/users/me/profile", paths);
        Assert.Contains("/api/v1/users/me/passengers", paths);
        Assert.Contains("/api/v1/users/me/passengers/{passengerId}", paths);

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/users/me/profile")).StatusCode);
        var putResponse = await client.PutAsJsonAsync("/api/v1/users/me/profile", new
        {
            fullName = "Test Customer"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, putResponse.StatusCode);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            (await client.GetAsync("/api/v1/users/me/passengers")).StatusCode);
        var createPassengerResponse = await client.PostAsJsonAsync("/api/v1/users/me/passengers", new
        {
            fullName = "Test Passenger"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, createPassengerResponse.StatusCode);

        var authorize = Assert.Single(typeof(ProfileController).GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>());
        Assert.Equal("CUSTOMER", authorize.Roles);
        var passengerAuthorize = Assert.Single(
            typeof(PassengersController).GetCustomAttributes(typeof(AuthorizeAttribute), true)
                .Cast<AuthorizeAttribute>());
        Assert.Equal("CUSTOMER", passengerAuthorize.Roles);
    }

    [Fact]
    public async Task Validation_runs_once_and_stops_invalid_requests_before_the_handler()
    {
        using var scope = factory.Services.CreateScope();
        var services = scope.ServiceProvider;
        var mediator = services.GetRequiredService<IMediator>();
        var counter = services.GetRequiredService<ProbeCounter>();
        Assert.Single(services.GetServices<IPipelineBehavior<ProbeRequest, int>>().OfType<ValidationBehavior<ProbeRequest, int>>());

        Assert.Equal(42, await mediator.Send(new ProbeRequest(42)));
        Assert.Equal(1, counter.Validations);
        Assert.Equal(1, counter.Handlers);
        await Assert.ThrowsAsync<ValidationException>(() => mediator.Send(new ProbeRequest(-1)));
        Assert.Equal(2, counter.Validations);
        Assert.Equal(1, counter.Handlers);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Module_registration_order_does_not_duplicate_validation(bool userFirst)
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(UserApiFactory.Settings).Build();
        var environment = factory.Services.GetRequiredService<IHostEnvironment>();
        if (userFirst)
        {
            services.AddUserModule(configuration);
            services.AddAuthModule(configuration, environment);
        }
        else
        {
            services.AddAuthModule(configuration, environment);
            services.AddUserModule(configuration);
        }

        Assert.Single(services, service => service.ServiceType == typeof(IPipelineBehavior<,>)
            && service.ImplementationType == typeof(ValidationBehavior<,>));
    }
}

public sealed class UserApiFactory : WebApplicationFactory<Program>
{
    internal static readonly Dictionary<string, string?> Settings = new()
    {
        ["ConnectionStrings:DefaultConnection"] = "Server=127.0.0.1,1;Database=UserModuleTests;Integrated Security=true;Encrypt=false;Connect Timeout=1",
        ["Jwt:Issuer"] = "UserModuleTests",
        ["Jwt:Audience"] = "UserModuleTests",
        ["Jwt:SecretKey"] = "TEST_ONLY_KEY_NOT_FOR_USE_OUTSIDE_TESTS_123456789",
        ["Email:Smtp:Enabled"] = "false"
    };

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(Settings));
        builder.ConfigureTestServices(services =>
        {
            // Job Auth chạy ngay khi startup có thể xóa account; test host không khởi động scheduler.
            foreach (var descriptor in services.Where(service => service.ServiceType == typeof(IHostedService)
                && service.ImplementationType == typeof(QuartzHostedService)).ToArray())
            {
                services.Remove(descriptor);
            }

            services.AddScoped<ProbeCounter>();
            services.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(ProbeRequest).Assembly));
            services.AddValidatorsFromAssembly(typeof(ProbeRequest).Assembly);
        });
    }
}

// Probe chỉ nằm trong test assembly, không thêm use case hoặc endpoint vào ứng dụng.
public sealed record ProbeRequest(int Value) : IRequest<int>;
public sealed class ProbeCounter
{
    public int Validations { get; set; }
    public int Handlers { get; set; }
}
public sealed class ProbeValidator : AbstractValidator<ProbeRequest>
{
    public ProbeValidator(ProbeCounter counter)
    {
        RuleFor(request => request.Value).Must(value =>
        {
            counter.Validations++;
            return value >= 0;
        });
    }
}
public sealed class ProbeHandler(ProbeCounter counter) : IRequestHandler<ProbeRequest, int>
{
    public Task<int> Handle(ProbeRequest request, CancellationToken cancellationToken)
    {
        counter.Handlers++;
        return Task.FromResult(request.Value);
    }
}

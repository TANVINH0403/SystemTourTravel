using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SystemTourTravel.BuildingBlocks.Validation;
using SystemTourTravel.Modules.User.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.User.Application.Abstractions.Passengers;
using SystemTourTravel.Modules.User.Application.Abstractions.Profiles;
using SystemTourTravel.Modules.User.Infrastructure.Authentication;
using SystemTourTravel.Modules.User.Infrastructure.Persistence;
using SystemTourTravel.Modules.User.Infrastructure.ReadModels;

namespace SystemTourTravel.Modules.User.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddUserModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
        }

        services.AddDbContext<UserDbContext>(options => options.UseSqlServer(connectionString));
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserContext, HttpCurrentUserContext>();
        services.AddScoped<ICustomerProfileWriter, CustomerProfileWriter>();
        services.AddScoped<ICustomerProfileReadService>(_ => new CustomerProfileReadService(connectionString));
        services.AddScoped<IPassengerWriter, PassengerWriter>();
        services.AddScoped<IPassengerReadService>(_ => new PassengerReadService(connectionString));

        var applicationAssembly = typeof(ICurrentUserContext).Assembly;
        services.AddMediatR(options => options.RegisterServicesFromAssembly(applicationAssembly));
        services.AddValidatorsFromAssembly(applicationAssembly);
        services.TryAddEnumerable(ServiceDescriptor.Transient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>)));

        return services;
    }
}

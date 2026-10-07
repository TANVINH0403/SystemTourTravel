using Microsoft.Extensions.DependencyInjection;

namespace SystemTourTravel.Modules.User.Presentation;

public static class DependencyInjection
{
    public static IMvcBuilder AddUserPresentation(this IMvcBuilder builder)
    {
        return builder.AddApplicationPart(typeof(DependencyInjection).Assembly);
    }
}

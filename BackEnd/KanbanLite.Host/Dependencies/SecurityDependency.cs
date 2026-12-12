using KanbanLite.Host.Services.Security;
using KanbanLite.SharedKernel.Abstractions.Security;

namespace KanbanLite.Host.Dependencies;

public static class SecurityDependency
{
    public static IServiceCollection AddCurrentUser(
        this IServiceCollection services)
    {
        services.AddHttpContextAccessor();

        services.AddScoped<ICurrentUser, CurrentUserService>();

        return services;
    }
}
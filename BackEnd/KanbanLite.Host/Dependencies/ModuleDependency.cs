
using KanbanLite.Identity.Infrastructure;
using KanbanLite.Notifications.Infrastructure;
using KanbanLite.Organizations.Infrastructure;
using KanbanLite.Boards.Infrastructure;
using KanbanLite.Cards.Infrastructure;


namespace KanbanLite.Host.Dependencies;

public static class ModuleDependency
{
    public static IServiceCollection AddModules(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentityModule(configuration);
        services.AddNotificationsModule(configuration);
        services.AddOrganizationsModule(configuration);
        services.AddBoardsModule(configuration);
        services.AddCardsModule(configuration);

        return services;
    }
}

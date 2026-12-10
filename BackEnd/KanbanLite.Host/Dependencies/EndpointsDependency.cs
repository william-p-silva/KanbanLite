

using KanbanLite.Identity.Presentation.Endpoints;

namespace KanbanLite.Host.Dependencies;

public static class EndpointsDependency
{
    public static RouteGroupBuilder AddEndpoints(this RouteGroupBuilder group)
    {
        group.MapUserEndpoints();

        return group;
    }
}

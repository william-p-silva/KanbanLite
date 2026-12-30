

using KanbanLite.Boards.Presentation.Endpoints.BoardEndpoints;
using KanbanLite.Boards.Presentation.Endpoints.BoardListEnpoints;
using KanbanLite.Identity.Presentation.Endpoints;
using KanbanLite.Organizations.Presentation.Endpoints;

namespace KanbanLite.Host.Dependencies;

public static class EndpointsDependency
{
    public static RouteGroupBuilder AddEndpoints(this RouteGroupBuilder group)
    {
        group.MapUserEndpoints();

        group.MapOrganizationEndpoints();

        group.MapBoardEndpoint();

        group.MapBoardListEnpoints();

        return group;
    }
}

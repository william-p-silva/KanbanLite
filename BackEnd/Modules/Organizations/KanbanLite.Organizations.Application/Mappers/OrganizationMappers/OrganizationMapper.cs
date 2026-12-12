

using KanbanLite.Organizations.Application.DTOs.Organization.Responses;
using KanbanLite.Organizations.Application.Mappers.OrganizationMemberMappers;
using KanbanLite.Organizations.Domain.Entity;
using KanbanLite.Organizations.Domain.Enums;

namespace KanbanLite.Organizations.Application.Mappers.OrganizationMappers;

public static class OrganizationMapper
{
    public static OrganizationResponse ToResponse(this Organization org)
    {
        var owner = org.Members?.FirstOrDefault(x => x.Role == OrganizationRole.Owner);

        return new OrganizationResponse
        {
            Id = org.Id,
            Title = org.Title,
            Description = org.Description,
            Status = org.Status.ToString(),
            Owner = owner?.ToResponse()
        };
    }
}

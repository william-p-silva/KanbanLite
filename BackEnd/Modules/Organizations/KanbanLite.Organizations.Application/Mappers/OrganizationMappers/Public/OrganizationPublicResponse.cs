using KanbanLite.Organizations.Application.Mappers.OrganizationMappers.Public;
using KanbanLite.Organizations.Application.Mappers.OrganizationMemberMappers.Public;
using KanbanLite.Organizations.Domain.Entity;
using KanbanLite.Organizations.Domain.Enums;
using KanbanLite.Organizations.PublicApi.DTOs.Organization.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace KanbanLite.Organizations.Application.Mappers.OrganizationMappers.Public;

public static class OrganizationPublicMapper
{
    public static OrganizationPublicResponse ToPublicResponse(this Organization org)
    {
        var owner = org.Members?.FirstOrDefault(x => x.Role == OrganizationRole.Owner);

        return new OrganizationPublicResponse
        {
            Id = org.Id,
            Title = org.Title,
            Description = org.Description,
            Status = org.Status.ToString(),
            Owner = owner?.ToPublicResponse(),
            Members = org.Members?
                            .Where(x => x.Role != OrganizationRole.Owner)
                            .Select(x => x.ToPublicResponse()).ToList()
        };
    }
}

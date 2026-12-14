using KanbanLite.Organizations.Domain.Entity;
using KanbanLite.Organizations.Domain.Enums;
using KanbanLite.Organizations.PublicApi.DTOs.OrganizationMember;
using KanbanLite.Organizations.PublicApi.Enums.Organization;
using KanbanLite.Organizations.PublicApi.Enums.OrganizationMember;
using KanbanLite.SharedKernel.Mappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace KanbanLite.Organizations.Application.Mappers.OrganizationMemberMappers.Public;

public static class OrganizationMemberPublicMapper
{
    public static OrganizationPublicMemberResponse ToPublicResponse(this OrganizationMember member)
    {
        return new OrganizationPublicMemberResponse
        {
            Id = member.Id,
            OrganizationId = member.OrganizationId,
            UserId = member.UserId,
            Role = EnumMapper
                .ParseEnumToEnum<OrganizationRolePublic, 
                    OrganizationRole>(member.Role),
            Status = EnumMapper
                .ParseEnumToEnum<OrganizationMemberStatusPublic, 
                    OrganizationMemberStatus>(member.Status),
            IsFavorite = member.IsFavorite
        };
    }
}
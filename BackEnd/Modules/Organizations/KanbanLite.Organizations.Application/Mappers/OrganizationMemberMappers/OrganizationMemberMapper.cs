
using KanbanLite.Organizations.Application.DTOs.OrganizationMember.Responses;
using KanbanLite.Organizations.Domain.Entity;

namespace KanbanLite.Organizations.Application.Mappers.OrganizationMemberMappers;

public static class OrganizationMemberMapper
{
    public static OrganizationMemberResponse ToResponse(this OrganizationMember member)
    {
        return new OrganizationMemberResponse
        {
            Id = member.Id,
            OrganizationId = member.OrganizationId,
            UserId = member.UserId,
            Role = member.Role.ToString(),
            Status = member.Status.ToString(),
            IsFavorite = member.IsFavorite
        };
    }
}

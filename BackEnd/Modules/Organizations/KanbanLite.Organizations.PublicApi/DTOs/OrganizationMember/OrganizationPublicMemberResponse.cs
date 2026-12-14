
using KanbanLite.Organizations.PublicApi.Enums.Organization;
using KanbanLite.Organizations.PublicApi.Enums.OrganizationMember;

namespace KanbanLite.Organizations.PublicApi.DTOs.OrganizationMember;

public sealed record OrganizationPublicMemberResponse
{
    public Guid Id { get; init; }
    public Guid OrganizationId { get; init; }
    public Guid UserId { get; init; }
    public OrganizationRolePublic Role { get; init; } 
    public OrganizationMemberStatusPublic Status { get; init; }
    public bool IsFavorite { get; init; }
}

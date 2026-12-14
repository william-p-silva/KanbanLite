
using KanbanLite.Organizations.PublicApi.DTOs.OrganizationMember;

namespace KanbanLite.Organizations.PublicApi.DTOs.Organization.Responses;

public sealed record OrganizationPublicResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public OrganizationPublicMemberResponse? Owner { get; init; } = null;
    public List<OrganizationPublicMemberResponse>? Members { get; init; } = null;
}

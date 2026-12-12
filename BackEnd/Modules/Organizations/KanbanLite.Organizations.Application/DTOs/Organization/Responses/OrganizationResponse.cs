

using KanbanLite.Organizations.Application.DTOs.OrganizationMember.Responses;

namespace KanbanLite.Organizations.Application.DTOs.Organization.Responses;

public sealed record OrganizationResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public OrganizationMemberResponse? Owner { get; init; } = null;
}

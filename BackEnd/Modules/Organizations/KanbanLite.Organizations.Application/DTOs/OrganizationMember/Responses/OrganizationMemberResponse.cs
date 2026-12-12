

using KanbanLite.Organizations.Domain.Enums;

namespace KanbanLite.Organizations.Application.DTOs.OrganizationMember.Responses;

public sealed record OrganizationMemberResponse
{
    public Guid Id { get; init; }
    public Guid OrganizationId { get; init; }
    public Guid UserId { get; init; }
    public string Role { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public bool IsFavorite { get; init; }
}

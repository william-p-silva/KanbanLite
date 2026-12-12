namespace KanbanLite.Organizations.Application.DTOs.Organization.Requests;

public sealed record CreateOrganizationRequest
{
    public required string Title { get; init; }
    public required string Description { get; init; }
}

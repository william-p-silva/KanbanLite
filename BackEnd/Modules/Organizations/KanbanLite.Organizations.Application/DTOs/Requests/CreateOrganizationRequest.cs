
namespace KanbanLite.Organizations.Application.DTOs.Requests;

public sealed record CreateOrganizationRequest
{
    public required string Title { get; init; }
    public required string Description { get; init; }
}

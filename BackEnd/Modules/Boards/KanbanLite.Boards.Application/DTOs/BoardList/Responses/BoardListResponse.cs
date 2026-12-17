
namespace KanbanLite.Boards.Application.DTOs.BoardList.Responses;

public sealed record BoardListResponse
{
    public Guid Id { get; init; }
    public Guid BoardId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; } = string.Empty;
    public decimal Position { get; init; }
    public bool IsFixed { get; init; }
    public string Color { get; init; } = string.Empty;
}



using KanbanLite.SharedKernel.Enums;

namespace KanbanLite.Boards.Application.DTOs.BoardList.Requests;

public sealed record CreateBoardListRequest
{
    public required Guid BoardId { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public required decimal Position { get; init; }
    public required Color Color { get; init; }
}

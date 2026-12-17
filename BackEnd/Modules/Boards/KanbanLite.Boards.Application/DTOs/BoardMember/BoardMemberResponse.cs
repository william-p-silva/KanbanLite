
using KanbanLite.Boards.Domain.Enums;

namespace KanbanLite.Boards.Application.DTOs.BoardMember;

public sealed record BoardMemberResponse
{
    public Guid Id { get; init; }
    public Guid BoardId { get; init; }
    public Guid UserId { get; init; }
    public string Role { get; init; } = string.Empty;
    public bool IsFavorite { get; init; }
}

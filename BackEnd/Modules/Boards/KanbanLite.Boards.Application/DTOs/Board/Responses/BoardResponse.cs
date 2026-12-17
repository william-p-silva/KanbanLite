

using KanbanLite.Boards.Application.DTOs.BoardList.Responses;
using KanbanLite.Boards.Application.DTOs.BoardMember;

namespace KanbanLite.Boards.Application.DTOs.Board.Responses;

public sealed record BoardResponse
{
    public Guid Id { get; init; }
    public Guid? OrganizationId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string Visibility { get; init; } = string.Empty;
    public string CoverColor { get; init; } = string.Empty;

    public BoardMemberResponse? Owner { get; init; } = new();
    public List<BoardMemberResponse> Members { get; init; } = new List<BoardMemberResponse>();

    public List<BoardListResponse> Lists { get; init; } = new List<BoardListResponse>();
}

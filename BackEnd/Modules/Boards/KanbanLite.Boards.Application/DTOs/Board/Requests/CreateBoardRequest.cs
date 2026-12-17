
using KanbanLite.Boards.Domain.Enums;
using KanbanLite.SharedKernel.Enums;

namespace KanbanLite.Boards.Application.DTOs.Board.Requests;

public sealed record CreateBoardRequest
{
    public required Guid? OrganizationId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required Color CoverColor { get; init; }
    public required BoardVisibility Visibility { get; init; }
}

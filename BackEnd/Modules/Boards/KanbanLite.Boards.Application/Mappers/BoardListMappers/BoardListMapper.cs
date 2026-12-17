

using KanbanLite.Boards.Application.DTOs.BoardList.Responses;
using KanbanLite.Boards.Domain.Entity;

namespace KanbanLite.Boards.Application.Mappers.BoardListMappers;

public static class BoardListMapper
{
    public static BoardListResponse ToResponse(this BoardList list)
    {
        return new BoardListResponse
        {
            Id = list.Id,
            BoardId = list.BoardId,
            Title = list.Title,
            Description = list.Description,
            Color = list.Color.ToString(),
            IsFixed = list.IsFixed,
            Position = list.Position
        };
    }
}

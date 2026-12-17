

using KanbanLite.Boards.Application.DTOs.Board.Responses;
using KanbanLite.Boards.Application.Mappers.BoardListMappers;
using KanbanLite.Boards.Application.Mappers.BoardMemberMappers;
using KanbanLite.Boards.Domain.Entity;

namespace KanbanLite.Boards.Application.Mappers.BoardMappers;

public static class BoardMapper
{

    public static BoardResponse ToResponse(this Board b)
    {
        var owner = b.Members.FirstOrDefault(x => x.Role == Domain.Enums.BoardRole.Owner);

        return new BoardResponse
        {
            Id = b.Id,
            Title = b.Title,
            Description = b.Description,
            Status = b.Status.ToString(),
            OrganizationId = b.OrganizationId,
            CoverColor = b.CoverColor.ToString(),
            Visibility = b.Visibility.ToString(),

            Owner = owner?.ToResponse(),
            Members = b.Members
                        .Where(x => x.Role != Domain.Enums.BoardRole.Owner)
                        .Select(x => x.ToResponse()).ToList(),

            Lists = b.BoardLists.Select(x => x.ToResponse()).ToList()
        };
    }
}


using KanbanLite.Boards.Application.DTOs.BoardMember;
using KanbanLite.Boards.Domain.Entity;

namespace KanbanLite.Boards.Application.Mappers.BoardMemberMappers;

public static class BoardMemberMapper
{

    public static BoardMemberResponse ToResponse(this BoardMember member)
    {
        return new BoardMemberResponse
        {
            Id = member.Id,
            BoardId = member.BoardId,
            UserId = member.UserId,
            Role = member.Role.ToString(),
            IsFavorite = member.IsFavorite
        };
    }
}

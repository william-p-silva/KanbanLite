

using KanbanLite.Boards.Domain.Enums;
using KanbanLite.SharedKernel.Entity;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Boards.Domain.Entity;

public class BoardMember : EntityBase
{
    public Guid BoardId { get; private set; }
    public Guid UserId { get; private set; }
    public BoardRole Role { get; private set; }
    public bool IsFavorite { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    internal BoardMember() { }

    private BoardMember(
        Guid id,
        Guid boardId, 
        Guid userId, 
        BoardRole role
        ) : base(id)
    {
        BoardId = boardId;
        UserId = userId;
        Role = role;
        IsFavorite = false;
    }

    public static BoardMember Create(
        Guid boardId,
        Guid userId,
        BoardRole role
        )
    {
        if (boardId == Guid.Empty)
            throw new BusinessRuleException("The board id cannot empty.", 
                code: "Boards.BoardMember.Create.BoardId");

        if (userId == Guid.Empty)
            throw new BusinessRuleException("The user id cannot empty.",
                code: "Boards.BoardMember.Create.UserId");

        if (!Enum.IsDefined(role))
            throw new BusinessRuleException(
                "The board role is invalid.",
                code: "Boards.BoardMember.Create.Role"
            );

        return new BoardMember(
            Guid.NewGuid(),
            boardId,
            userId,
            role
            );
    }
}

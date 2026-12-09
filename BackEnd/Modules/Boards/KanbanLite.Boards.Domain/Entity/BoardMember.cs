

using KanbanLite.Boards.Domain.Enums;
using KanbanLite.SharedKernel.Entity;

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
        BoardRole role) : base(id)
    {
        BoardId = boardId;
        UserId = userId;
        Role = role;
        IsFavorite = false;
    }
}

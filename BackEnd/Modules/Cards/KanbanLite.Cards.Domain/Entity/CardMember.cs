
using KanbanLite.SharedKernel.Entity;

namespace KanbanLite.Cards.Domain.Entity;

public class CardMember : EntityBase
{
    public Guid BoardMemberId { get; private set; }
    public Guid CardId { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    internal CardMember() { }

    private CardMember(
        Guid id,
        Guid boardMemberId, 
        Guid cardId) : base(id)
    {
        BoardMemberId = boardMemberId;
        CardId = cardId;
    }
}


using KanbanLite.SharedKernel.Entity;

namespace KanbanLite.Cards.Domain.Entity;

public class CardTag : EntityBase
{
    public Guid TagId { get; private set; }
    public Guid CardId { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    internal CardTag() { }

    private CardTag(
        Guid id,
        Guid tagId,
        Guid cardId) : base(id)
    {
        TagId = tagId;
        CardId = cardId;
    }
}



using KanbanLite.SharedKernel.Entity;

namespace KanbanLite.Cards.Domain.Entity;

public class Comment : EntityBase
{
    public Guid AuthorBoardMemberId { get; private set; }
    public Guid CardId { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    internal Comment() { }

    private Comment(
        Guid id,
        Guid authorBoardMemberId,
        Guid cardId,
        string content) : base(id)
    {
        AuthorBoardMemberId = authorBoardMemberId;
        CardId = cardId;
        Content = content;
    }
}

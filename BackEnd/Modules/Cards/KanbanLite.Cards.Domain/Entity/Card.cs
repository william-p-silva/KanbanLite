
using KanbanLite.SharedKernel.Entity;
using KanbanLite.SharedKernel.Enums;

namespace KanbanLite.Cards.Domain.Entity;

public class Card : AggregateRoot
{
    public Guid BoardListId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Position { get; private set; }
    public Color Color { get; private set; }
    public bool IsCompleted { get; private set; }
    public DateTime? ArchivedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public DateTime? DueDate { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    private readonly List<CardMember> _cardMembers = new();
    private readonly List<CardTag> _cardTags = new();
    private readonly List<Comment> _comments = new();
    private readonly List<Attachment> _attachments = new();

    public IReadOnlyCollection<CardMember> CardMembers => _cardMembers.AsReadOnly();
    public IReadOnlyCollection<CardTag> CardTags => _cardTags.AsReadOnly();
    public IReadOnlyCollection<Comment> Comments => _comments.AsReadOnly();
    public IReadOnlyCollection<Attachment> Attachments => _attachments.AsReadOnly();

    internal Card() {  }

    private Card(
        Guid id,
        Guid boardListId,
        string title,
        string description,
        decimal position,
        Color color,
        DateTime? dueDate
        ) : base(id)
    {
        BoardListId = boardListId;
        Title = title;
        Description = description;
        Position = position;
        Color = color;
        DueDate = dueDate;
        IsCompleted = false;
        ArchivedAt = null;
        CompletedAt = null;
        UpdatedAt = null;
        DeletedAt = null;
    }
}

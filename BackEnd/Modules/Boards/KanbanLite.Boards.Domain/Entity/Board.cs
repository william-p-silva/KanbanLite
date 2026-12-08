
using KanbanLite.Boards.Domain.Enums;
using KanbanLite.SharedKernel.Entity;
using KanbanLite.SharedKernel.Enums;

namespace KanbanLite.Boards.Domain.Entity;

public class Board : AggregateRoot
{
    public Guid? OrganizationId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public BoardStatus Status { get; private set; }
    public BoardVisibility Visibility { get; private set; }
    public Color CoverColor { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    internal Board() { }

    private Board(
        Guid id,
        Guid? organizationId,
        string title,
        string description,
        Color coverColor,
        BoardVisibility visibility
        ) : base(id)
    {
        OrganizationId = organizationId ?? Guid.Empty;
        Title = title;
        Description = description;
        CoverColor = coverColor;
        Visibility = visibility;
        Status = BoardStatus.Active;
    }
}


using KanbanLite.SharedKernel.Entity;
using KanbanLite.SharedKernel.Enums;

namespace KanbanLite.Boards.Domain.Entity;

public class BoardList : EntityBase
{
    public Guid BoardId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; } = string.Empty;
    public decimal Position { get; private set; }
    public bool IsFixed { get; private set; }
    public Color Color { get; private set; }
    public DateTime? ArchivedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    internal BoardList() { }

    private BoardList(
        Guid id,
        Guid boardId, 
        string title, 
        string? description, 
        decimal position, 
        Color color) : base(id)
    {
        BoardId = boardId;
        Title = title;
        Description = description ?? string.Empty;
        Position = position;
        Color = color;
        IsFixed = false;
        ArchivedAt = null;
        DeletedAt = null;
    }
}

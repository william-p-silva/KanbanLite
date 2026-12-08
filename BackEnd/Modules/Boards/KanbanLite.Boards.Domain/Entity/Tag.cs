

using KanbanLite.SharedKernel.Entity;
using KanbanLite.SharedKernel.Enums;

namespace KanbanLite.Boards.Domain.Entity;

public class Tag : EntityBase
{
    public Guid BoardId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Color Color { get; private set; }
    public bool IsFixed { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    internal Tag() { }
    private Tag(
        Guid id,
        Guid boardId,
        string name,
        Color color) : base(id)
    {
        BoardId = boardId;
        Name = name;
        Color = color;
    }
}

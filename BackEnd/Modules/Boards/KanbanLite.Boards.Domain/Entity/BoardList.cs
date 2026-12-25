
using KanbanLite.Boards.Domain.Constants.ErrorCodes;
using KanbanLite.SharedKernel.Entity;
using KanbanLite.SharedKernel.Enums;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Boards.Domain.Entity;

public class BoardList : EntityBase
{
    public Guid BoardId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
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
        Color color
        ) : base(id)
    {
        BoardId = boardId;
        Title = title;
        Description = description;
        Position = position;
        Color = color;
        IsFixed = false;
        ArchivedAt = null;
        DeletedAt = null;
    }

    public static BoardList Create(
        Guid boardId,
        string title,
        string? description,
        decimal position,
        Color color
        )
    {
        if (boardId == Guid.Empty)
            throw new BusinessRuleException(
                "The board id is invalid.",
                code: BoardListErrorCodes.Create.BoardId);

        var normalizedTitle = title?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(normalizedTitle))
            throw new BusinessRuleException("The title cannot be null or empty.", code: BoardListErrorCodes.Create.Title);

        if (normalizedTitle.Length is < 4 or > 150)
            throw new BusinessRuleException("The title must be between 4 and 150 characters long.", code: BoardListErrorCodes.Create.Title);

        string? normalizedDescription = null;
        if (description is not null)
        {
            var trimmed = description.Trim();
            if (trimmed.Length > 1000)
                throw new BusinessRuleException("The description must be at most 1000 characters long.", code: BoardListErrorCodes.Create.Description);

            normalizedDescription = trimmed;
        }

        if (!Enum.IsDefined<Color>(color))
            throw new BusinessRuleException(
                "The board list color is invalid.",
                code: BoardListErrorCodes.Create.Color);

        if (position < 0 || position > 50)
            throw new BusinessRuleException(
                "The position must be beetwen 0 and 50 number long.",
                code: BoardListErrorCodes.Create.Position);

        var list = new BoardList(
            id: Guid.NewGuid(),
            boardId: boardId,
            title: normalizedTitle,
            description: normalizedDescription,
            position: position,
            color: color
            );


        return list;
    }
}

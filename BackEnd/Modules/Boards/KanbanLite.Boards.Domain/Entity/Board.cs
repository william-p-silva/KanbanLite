using KanbanLite.Boards.Domain.Constants.ErrorCodes;
using KanbanLite.Boards.Domain.Enums;
using KanbanLite.SharedKernel.Entity;
using KanbanLite.SharedKernel.Enums;
using KanbanLite.SharedKernel.Exceptions;
using System.Data;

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

    private readonly List<BoardInvitation> _invitations = new();
    private readonly List<BoardList> _boardLists = new();
    private readonly List<BoardMember> _members = new();
    private readonly List<Tag> _tags = new();

    public IReadOnlyCollection<BoardInvitation> Invitations => _invitations.AsReadOnly();
    public IReadOnlyCollection<BoardList> BoardLists => _boardLists.AsReadOnly();
    public IReadOnlyCollection<BoardMember> Members => _members.AsReadOnly();
    public IReadOnlyCollection<Tag> Tags => _tags.AsReadOnly();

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
        OrganizationId = organizationId;
        Title = title;
        Description = description;
        CoverColor = coverColor;
        Visibility = visibility;
        Status = BoardStatus.Active;
    }

    public static Board Create(
        Guid ownerId,
        Guid? organizationId,
        string title,
        string description,
        Color coverColor,
        BoardVisibility visibility
        )
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidStateException("Title board cannot be null or empty.", 
                code: BoardErrorCodes.Create.Title
                );
        if (title.Count() <= 3 || title.Count() >= 151)
            throw new BusinessRuleException("Title must be beetwen 4 and 150 characters long.",
                code: BoardErrorCodes.Create.Title
                );

        if (string.IsNullOrWhiteSpace(description))
            throw new InvalidStateException("Description cannot be null or empty.",
                code: BoardErrorCodes.Create.Description
                );
        if (description.Count() <= 3 || description.Count() >= 1001)
            throw new BusinessRuleException("Description must be beetwen 4 and 1000 characters long.",
                code: BoardErrorCodes.Create.Description
                );

        if (organizationId != null && organizationId == Guid.Empty)
            throw new BusinessRuleException(
                "The organization ID cannot be empty. If it is not an organization, set it to null.",
                code: BoardErrorCodes.Create.OrganizationId
                );

        if (!Enum.IsDefined(coverColor))
            throw new BusinessRuleException(
                "The board color is invalid.",
                code: BoardErrorCodes.Create.CoverColor
            );

        if (!Enum.IsDefined(visibility))
            throw new BusinessRuleException(
                "The board visibility is invalid.",
                code: BoardErrorCodes.Create.Visibility
            );

        var board = new Board(
            id: Guid.NewGuid(),
            organizationId: organizationId,
            title: title,
            description: description,
            coverColor: coverColor,
            visibility: visibility
            );

        board._members.Add(BoardMember.Create(
            board.Id,
            ownerId, 
            BoardRole.Owner));

        return board;
    }

    public void EnsureCanCreateList(Guid userId)
    {
        var member = Members.FirstOrDefault(
            x => x.UserId == userId
        ) ?? throw new BusinessRuleException(
            "User is not a member of this board."
        );

        if (member.Role == BoardRole.Viewer)
            throw new BusinessRuleException(
                "User cannot create lists."
            );
    }
}

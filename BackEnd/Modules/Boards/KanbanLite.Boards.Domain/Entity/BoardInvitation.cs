

using KanbanLite.Boards.Domain.Enums;
using KanbanLite.SharedKernel.Entity;
using KanbanLite.SharedKernel.Exceptions;
using KanbanLite.SharedKernel.ValueObjects;

namespace KanbanLite.Boards.Domain.Entity;

public class BoardInvitation : EntityBase
{
    public Guid BoardId { get; private set; }
    public Guid InvitedByBoardMemberId { get; private set; }
    public Email Email { get; private set; } = Email.Create(string.Empty);
    public BoardRole Role { get; private set; }
    public InvitationStatus Status { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RespondedAt { get; private set; }

    internal BoardInvitation() { }

    private BoardInvitation(
        Guid id,
        Guid boardId,
        Guid invitedByBoardMemberId,
        string email,
        BoardRole role,
        string tokenHash) : base(id)
    {
        BoardId = boardId;
        InvitedByBoardMemberId = invitedByBoardMemberId;
        Email = Email.Create(email);
        Role = role;
        TokenHash = tokenHash;
        Status = InvitationStatus.Pending;
        ExpiresAt = DateTime.UtcNow.AddDays(2);
    }

}

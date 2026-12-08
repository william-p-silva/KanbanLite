
using KanbanLite.Organizations.Domain.Enums;
using KanbanLite.SharedKernel.Entity;
using KanbanLite.SharedKernel.ValueObjects;

namespace KanbanLite.Organizations.Domain.Entity;

public class OrganizationInvitation : EntityBase
{
    public Guid OrganizationId { get; private set; }
    public Guid InvitedByUserId { get; private set; }
    public Email Email { get; private set; } = Email.Create(string.Empty);
    public OrganizationRole Role { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public InvitationStatus Status { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RespondedAt { get; private set; }

    internal OrganizationInvitation() { }

    private OrganizationInvitation(
        Guid id,
        Guid organizationId,
        Guid invitedByUserId,
        string email,
        OrganizationRole role,
        string tokenHash
        ) : base(id)
    {
        OrganizationId = organizationId;
        InvitedByUserId = invitedByUserId;
        Email = Email.Create(email);
        Role = role;
        TokenHash = tokenHash;
        Status = InvitationStatus.Pending;
        ExpiresAt = DateTime.UtcNow.AddDays(2);
    }

    public static OrganizationInvitation Create(
        Guid organizationId,
        Guid invitedByUserId,
        string email,
        OrganizationRole role,
        string tokenHash)
    {
        if (organizationId == Guid.Empty)
            throw new ArgumentException("OrganizationId cannot be empty.");
        if (invitedByUserId == Guid.Empty)
            throw new ArgumentException("InvitedByUserId cannot be empty.");
        if (string.IsNullOrWhiteSpace(tokenHash))
            throw new ArgumentException("TokenHash cannot be empty.");
       
        return new OrganizationInvitation(
            Guid.NewGuid(),
            organizationId,
            invitedByUserId,
            email,
            role,
            tokenHash);
    }
}

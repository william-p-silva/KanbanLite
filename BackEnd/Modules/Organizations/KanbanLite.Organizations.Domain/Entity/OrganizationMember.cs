

using KanbanLite.Organizations.Domain.Enums;
using KanbanLite.SharedKernel.Entity;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Organizations.Domain.Entity;

public class OrganizationMember : EntityBase
{
    public Guid OrganizationId { get; private set; }
    public Guid UserId { get; private set; }
    public OrganizationRole Role { get; private set; }
    public OrganizationMemberStatus Status { get; private set; }
    public bool IsFavorite { get; private set; }
    public DateTime? DeletedAt { get; private set; }


    private OrganizationMember() { }

    private OrganizationMember(
        Guid organizationId,
        Guid userId,
        OrganizationRole role
        ) : base(Guid.NewGuid())
    {      

        OrganizationId = organizationId;
        UserId = userId;
        Role = role;
        Status = OrganizationMemberStatus.Active;
        IsFavorite = false;
        DeletedAt = null;
    }

    public static OrganizationMember Create(
    Guid organizationId,
    Guid userId,
    OrganizationRole role
    ) 
    {
        if (organizationId == Guid.Empty)
            throw new InvalidStateException("OrganizationId cannot be empty.");
        if (userId == Guid.Empty)
            throw new InvalidStateException("UserId cannot be empty.");

        return new OrganizationMember(organizationId, userId, role);
    }
}

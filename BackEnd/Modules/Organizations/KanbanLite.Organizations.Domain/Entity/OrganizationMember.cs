

using KanbanLite.Organizations.Domain.Constants.ErrorCodes;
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
            throw new BusinessRuleException("OrganizationId cannot be empty.",
                code: OrganizationMemberErrorCodes.Create.OrganizationId
                );

        if (userId == Guid.Empty)
            throw new BusinessRuleException("UserId cannot be empty.",
                code: OrganizationMemberErrorCodes.Create.UserId
                );

        if (!Enum.IsDefined(role))
            throw new BusinessRuleException("The role member organization is invalid.",
                code: OrganizationMemberErrorCodes.Create.Role
                );

        return new OrganizationMember(
            organizationId, 
            userId, 
            role
            );
    }
}

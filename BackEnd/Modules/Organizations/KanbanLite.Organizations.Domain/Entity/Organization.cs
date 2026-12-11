

using KanbanLite.Organizations.Domain.Enums;
using KanbanLite.Organizations.Domain.Events;
using KanbanLite.SharedKernel.Entity;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Organizations.Domain.Entity;

public class Organization : AggregateRoot
{
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public OrganizationStatus Status { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    private readonly List<OrganizationMember> _members = new();
    private readonly List<OrganizationInvitation> _invitations = new();

    public IReadOnlyCollection<OrganizationMember> Members => _members.AsReadOnly();
    public IReadOnlyCollection<OrganizationInvitation> Invitations => _invitations.AsReadOnly();

    private Organization() { }

    private Organization(
        Guid id,
        string title,
        string description) : base(id)
    {
        Title = title;
        Description = description;
        Status = OrganizationStatus.Active;
        DeletedAt = null;
    }

    public static Organization Create(
        string title, 
        string description,
        Guid userId)
    {
        if(string.IsNullOrWhiteSpace(title))
            throw new InvalidStateException("Title cannot be empty.");

        var titleLength = title.Trim().Length;
        if (titleLength < 3 || titleLength > 150)
            throw new InvalidStateException("Title must be between 3 and 150 characters.");

        if (string.IsNullOrWhiteSpace(description))
            throw new InvalidStateException("Description cannot be empty.");

        var descriptionLength = description.Trim().Length;
        if (descriptionLength < 3 || descriptionLength > 1000)
            throw new InvalidStateException("Description must be between 3 and 1000 characters.");

        var organization = new Organization(
            Guid.NewGuid(), 
            title, 
            description);

        organization._members.Add(
            OrganizationMember.Create(
                organization.Id, 
                userId, 
                OrganizationRole.Owner));

        return organization;
    }
}

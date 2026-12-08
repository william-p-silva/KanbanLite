

using KanbanLite.Identity.Domain.Enums;
using KanbanLite.Identity.Domain.ValueObjects;
using KanbanLite.SharedKernel.Entity;
using KanbanLite.SharedKernel.Exceptions;
using KanbanLite.SharedKernel.ValueObjects;

namespace KanbanLite.Identity.Domain.Entity;

public sealed class User : EntityBase
{
    public Name Name { get; private set; } = Name.Create(string.Empty);
    public Email Email { get; private set; } = Email.Create(string.Empty);
    public string PasswordHash { get; set; } = string.Empty;
    public SystemRole SystemRole { get; private set; }
    public Status Status { get; private set; }
    public string AvatarUrl { get; private set; } = string.Empty;
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    internal User() { }

    private User(
        string name, 
        string email, 
        string passwordHash, 
        Status status) : base(Guid.NewGuid())
    {
        Id = Guid.NewGuid();
        Name = Name.Create(name);
        Email = Email.Create(email);
        PasswordHash = passwordHash;
        Status = status;
        CreatedAt = DateTime.UtcNow;
    }

    public static User Create(
        string name,
        string email,
        string passwordHash,
        Status status)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new InvalidStateException("Password hash cannot be null or empty.", code: "user.create");

        if (status != Status.Active)
            throw new BusinessRuleException("Only active users can be created.", code: "user.create");

        return new User(name, email, passwordHash, status);
    }
}

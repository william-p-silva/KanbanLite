

using KanbanLite.Identity.Domain.Enums;
using KanbanLite.Identity.Domain.ValueObjects;
using KanbanLite.SharedKernel.Entity;
using KanbanLite.SharedKernel.Exceptions;
using KanbanLite.SharedKernel.ValueObjects;
using System.Data;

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
        Guid id,
        string name, 
        string email,
        SystemRole role,
        string passwordHash) : base(id)
    {
        Name = Name.Create(name);
        Email = Email.Create(email);
        PasswordHash = passwordHash;
        SystemRole = role;
        Status = Status.Active;
    }

    public static User Create(
        string name,
        string email,
        SystemRole role,
        string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new BusinessRuleException("Password hash cannot be null or empty.", code: "user.create");

        return new User(Guid.NewGuid(),name, email, role, passwordHash);
    }
}

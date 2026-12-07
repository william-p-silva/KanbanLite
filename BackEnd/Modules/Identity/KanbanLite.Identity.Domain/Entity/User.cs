

using KanbanLite.Identity.Domain.Enums;
using KanbanLite.Identity.Domain.ValueObjects;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Identity.Domain.Entity;

public sealed class User
{
    public Guid Id { get; private set; }
    public Name Name { get; private set; }
    public Email Email { get; private set; }
    public string PasswordHash { get; set; }
    public SystemRole SystemRole { get; private set; }
    public Status Status { get; private set; }
    public string AvatarUrl { get; private set; } = string.Empty;
    public DateTime? UpdatedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public User(
        string name, 
        string email, 
        string passwordHash, 
        Status status)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new InvalidStateException("Password hash cannot be null or empty.");

        Id = Guid.NewGuid();
        Name = Name.Create(name);
        Email = Email.Create(email);
        PasswordHash = passwordHash;
        Status = status;
        CreatedAt = DateTime.UtcNow;
    }
}

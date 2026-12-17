

using KanbanLite.Identity.Domain.Constants.ErrorCodes;
using KanbanLite.Identity.Domain.Enums;
using KanbanLite.Identity.Domain.ValueObjects;
using KanbanLite.SharedKernel.Entity;
using KanbanLite.SharedKernel.Exceptions;
using KanbanLite.SharedKernel.ValueObjects;

namespace KanbanLite.Identity.Domain.Entity;

public sealed class User : EntityBase
{
    public Name Name { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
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
        if (!IsValidBcryptHash(passwordHash))
            throw new BusinessRuleException(
                "The password hash is not a valid BCrypt hash",
                code: UserErrorCodes.Create.Password
                );

        return new User(Guid.NewGuid(),name, email, role, passwordHash);
    }

    private static bool IsValidBcryptHash(string hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            return false;

        return System.Text.RegularExpressions.Regex.IsMatch(
            hash,
            @"^\$2[aby]\$\d{2}\$[./A-Za-z0-9]{53}$"
        );
    }
}

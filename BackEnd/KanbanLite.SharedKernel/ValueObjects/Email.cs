
using KanbanLite.SharedKernel.Exceptions;
using System.ComponentModel.DataAnnotations;

namespace KanbanLite.SharedKernel.ValueObjects;

public sealed record Email
{
    public string Value { get; private set; } = string.Empty;

    internal Email() { }

    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new BusinessRuleException("Email cannot be null or empty.", code: "Shared.Email");

        var email = value.Trim().ToLowerInvariant();
        if (email.Length < 5 || email.Length > 250)
            throw new BusinessRuleException("Email must be between 5 and 250 characters long.", code: "Shared.Email");

        var validator = new EmailAddressAttribute();
        if (!validator.IsValid(email))
            throw new BusinessRuleException("Email is not valid.", code: "Shared.Email");

        return new Email { Value = email };
    }

    public override string ToString() => Value;
}

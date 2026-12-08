

using KanbanLite.SharedKernel.Exceptions;
using System.ComponentModel.DataAnnotations;

namespace KanbanLite.Organizations.Domain.ValueObjects;

public sealed record Email
{
    public string Value { get; private set; } = string.Empty;

    internal Email() { }

    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidStateException("Email cannot be null or empty.");

        var email = value.Trim().ToLowerInvariant();
        if (email.Length < 5 || email.Length > 250)
            throw new InvalidStateException("Email must be between 5 and 250 characters long.");

        var validator = new EmailAddressAttribute();
        if (!validator.IsValid(email))
            throw new InvalidStateException("Email is not valid.");

        return new Email { Value = email };
    }
}

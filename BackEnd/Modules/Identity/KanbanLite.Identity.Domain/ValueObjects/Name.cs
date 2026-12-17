
using KanbanLite.Identity.Domain.Constants.ErrorCodes;
using KanbanLite.SharedKernel.Exceptions;
using System.Text.RegularExpressions;

namespace KanbanLite.Identity.Domain.ValueObjects;

public sealed record Name
{
    private static readonly Regex NomeRegex = new(
        @"^[\p{L}]+(?:[\s'-][\p{L}]+)+$",
        RegexOptions.Compiled);

    public string Value { get; private set; } = string.Empty;

    private Name(string value) => Value = value;

    internal Name() { }

    public static Name Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new BusinessRuleException("Name cannot be null or empty.", 
                code: NameErrorCodes.Create.Value);

        var name = value.Trim();

        if (name.Length < 3 || name.Length > 150)
            throw new BusinessRuleException("Name must be between 3 and 150 characters long.", 
                code: NameErrorCodes.Create.Value);

        if (!NomeRegex.IsMatch(name))
            throw new BusinessRuleException("Name Invalid.", code: NameErrorCodes.Create.Value);

        return new Name(name);
    }

    public override string ToString() => Value;
}

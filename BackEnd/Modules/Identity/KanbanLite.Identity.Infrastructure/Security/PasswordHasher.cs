

using KanbanLite.Identity.Application.Interfaces.Security;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Identity.Infrastructure.Security;

public sealed class PasswordHasher : IPasswordHasher
{
    public string GenerateHash(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new BusinessRuleException("Passwor cannot be null or empty", code: "identity.User.Password");

        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}


namespace KanbanLite.Identity.Application.Interfaces.Security;

public interface IPasswordHasher
{
    string GenerateHash(string password);

    bool VerifyPassword(string password, string hash);
}

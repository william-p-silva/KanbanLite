
namespace KanbanLite.Identity.Application.Interfaces.Security;

public interface IPasswordHasher
{
    string GenerateHash(string password);

    bool Verifypassword(string password, string hash);
}

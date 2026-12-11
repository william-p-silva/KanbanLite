

using KanbanLite.Identity.Domain.Entity;

namespace KanbanLite.Identity.Application.Interfaces.Security;

public interface ITokenService
{
    string GenerateToken(User user);
}

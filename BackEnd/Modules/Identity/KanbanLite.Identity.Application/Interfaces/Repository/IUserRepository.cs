

using KanbanLite.Identity.Domain.Entity;
using KanbanLite.Identity.Domain.Enums;

namespace KanbanLite.Identity.Application.Interfaces.Repository;

public interface IUserRepository
{
    Task AddAsync(User user);
    Task<User?> FindByIdAsync(Guid id, Status? status = null, CancellationToken cancellation = default);
    Task<User?> FindByEmailAsync(string email, Status? status = null, CancellationToken cancellation = default);
    Task<List<User>> GetListAsync(Status? status = null, CancellationToken cancellation = default);
}



using KanbanLite.Identity.Application.Interfaces.Repository;
using KanbanLite.Identity.Domain.Entity;
using KanbanLite.Identity.Domain.Enums;
using KanbanLite.Identity.Infrastructure.Data.Context;
using KanbanLite.SharedKernel.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace KanbanLite.Identity.Infrastructure.Data.Repositorys;

public class UserRepository(IdentityDbContext context) : IUserRepository
{
    public async Task AddAsync(User user)
    {
        await context.Users.AddAsync(user);
    }

    public async Task<User?> FindByIdAsync(
        Guid id, Status? status = null, CancellationToken cancellation = default)
    {
        return await context.Users
            .AsTracking()
            .FirstOrDefaultAsync(x => x.Id == id 
                && (status == null || x.Status == status), cancellation);
    }

    public async Task<User?> FindByEmailAsync(
        Email email, Status? status = null, CancellationToken cancellation = default)
    {
        return await context.Users
            .AsTracking()
            .FirstOrDefaultAsync(x => x.Email == email 
                && (status == null || x.Status == status), cancellation);
    }

    public async Task<List<User>> GetListAsync(
        Status? status = null, CancellationToken cancellation = default)
    {
        return await context.Users
            .AsNoTracking()
            .Where(x => status == null || x.Status == status)
            .ToListAsync(cancellation);
    }
}

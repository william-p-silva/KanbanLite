

using KanbanLite.Identity.Application.Interfaces.Repository;
using KanbanLite.Identity.Infrastructure.Data.Context;

namespace KanbanLite.Identity.Infrastructure.Data.Repositorys;

public class UnitOfWork(IdentityDbContext context) : IUnitOfWork
{
    public async Task<int> CommitAsync(CancellationToken cancellation = default)
    {
        return await context.SaveChangesAsync(cancellation);
    }
}


using KanbanLite.Organizations.Application.Interfaces.Repositorys;
using KanbanLite.Organizations.Infrastructure.Data.Context;

namespace KanbanLite.Organizations.Infrastructure.Data.Repository;

public class UnitOfWork(OrganizationsDbContext context) : IUnitOfWork
{
    public async Task<int> CommitAsync(CancellationToken cancellation = default)
    {
        return await context.SaveChangesAsync(cancellation);
    }
}



using KanbanLite.Boards.Application.Interfaces.Repositorys;
using KanbanLite.Boards.Infrastructure.Data.Context;

namespace KanbanLite.Boards.Infrastructure.Data.Repositorys;

public class UnitOfWork(BoardsDbContext context) : IUnitOfWork
{
    public async Task<int> CommitAsync(CancellationToken cancellation)
    {
        return await context.SaveChangesAsync(cancellation);
    }
}

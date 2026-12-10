

namespace KanbanLite.Identity.Application.Interfaces.Repository;

public interface IUnitOfWork
{
    Task<int> CommitAsync(CancellationToken cancellation = default);
}

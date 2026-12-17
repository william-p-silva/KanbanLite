
namespace KanbanLite.Boards.Application.Interfaces.Repositorys;

public interface IUnitOfWork
{
    Task<int> CommitAsync(CancellationToken cancellation);
}

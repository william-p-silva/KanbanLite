
namespace KanbanLite.Organizations.Application.Interfaces.Repositorys;

public interface IUnitOfWork
{
    Task<int> CommitAsync(CancellationToken cancellation = default);
}

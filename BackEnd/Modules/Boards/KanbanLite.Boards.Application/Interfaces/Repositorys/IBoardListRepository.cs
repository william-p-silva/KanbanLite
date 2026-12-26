

using KanbanLite.Boards.Domain.Entity;

namespace KanbanLite.Boards.Application.Interfaces.Repositorys;

public interface IBoardListRepository
{
    Task AddAsync(
        BoardList boardList, 
        CancellationToken cancellation = default);

    Task<BoardList?> FindById(
        Guid boardId,
        Guid boardListId,
        bool includeArchived = false,
        bool includeDeleted = false,
        CancellationToken cancellation = default
        );

    Task<BoardList?> FindByTitle(
        Guid boardId,
        string title,
        bool includeArchived = false,
        bool includeDeleted = false,
        CancellationToken cancellation = default
        );

    Task<List<BoardList>> GetList(
        Guid boardId,
        bool includeArchived = false,
        bool includeDeleted = false,
        CancellationToken cancellation = default
        );
}

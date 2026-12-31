
using KanbanLite.Boards.Domain.Entity;
using KanbanLite.Boards.Domain.Enums;

namespace KanbanLite.Boards.Application.Interfaces.Repositorys;

public interface IBoardRepository
{
    Task AddAsync(
        Board board,
        CancellationToken cancellation = default
    );

    Task<Board?> FindById(
        Guid id,
        bool includeLists = false,
        bool includeMembers = false,
        BoardStatus? boardStatus = null,
        CancellationToken cancellation = default
    );

    Task<Board?> FindByTitle(
        Guid userId,
        string title,
        Guid? organizationId = null,
        IEnumerable<BoardRole>? roles = null,
        bool includeLists = false,
        bool includeMembers = false,
        BoardStatus? boardStatus = null,
        CancellationToken cancellation = default
    );

    Task<Board?> FindByIdWithUserId(
        Guid boardId,
        Guid userId,
        bool isTracking,
        IEnumerable<BoardRole>? roles = null,
        bool includeLists = false,
        bool includeMembers = false,
        BoardStatus? boardStatus = null,
        CancellationToken cancellation = default
    );

    Task<List<Board>> GetList(
        Guid userId,
        bool includeLists = false,
        bool includeMembers = false,
        BoardStatus? boardStatus = null,
        CancellationToken cancellation = default
    );

}

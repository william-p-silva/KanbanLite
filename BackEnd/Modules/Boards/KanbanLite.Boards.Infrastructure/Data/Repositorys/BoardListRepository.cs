
using KanbanLite.Boards.Application.Interfaces.Repositorys;
using KanbanLite.Boards.Domain.Entity;
using KanbanLite.Boards.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace KanbanLite.Boards.Infrastructure.Data.Repositorys;

public class BoardListRepository(BoardsDbContext context) : IBoardListRepository
{
    public async Task AddAsync(BoardList boardList, CancellationToken cancellation = default)
    {
        await context.BoardLists.AddAsync(boardList, cancellation);
    }

    public Task<BoardList?> FindById(
        Guid boardId,
        Guid boardListId,
        bool includeArchived = false,
        bool includeDeleted = false,
        CancellationToken cancellation = default)
    {
        return BuildQuery(boardId, includeArchived, includeDeleted)
            .FirstOrDefaultAsync(x => x.Id == boardListId, cancellation);
    }

    public Task<BoardList?> FindByTitle(
        Guid boardId,
        string title,
        bool includeArchived = false,
        bool includeDeleted = false,
        CancellationToken cancellation = default)
    {
        return BuildQuery(boardId, includeArchived, includeDeleted)
            .FirstOrDefaultAsync(x => x.Title == title, cancellation);
    }

    public async Task<List<BoardList>> GetList(
        Guid boardId,
        bool includeArchived = false,
        bool includeDeleted = false,
        CancellationToken cancellation = default)
    {
        return await BuildQuery(boardId, includeArchived, includeDeleted)
            .OrderBy(x => x.Position)
            .ToListAsync(cancellation);
    }

    private IQueryable<BoardList> BuildQuery(
        Guid boardId,
        bool includeArchived,
        bool includeDeleted)
    {
        var query = context.BoardLists.Where(x => x.BoardId == boardId);

        if (!includeArchived)
            query = query.Where(x => x.ArchivedAt == null);

        if (!includeDeleted)
            query = query.Where(x => x.DeletedAt == null);

        return query;
    }
}
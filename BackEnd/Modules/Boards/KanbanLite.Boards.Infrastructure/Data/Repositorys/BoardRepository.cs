using KanbanLite.Boards.Application.Interfaces.Repositorys;
using KanbanLite.Boards.Domain.Entity;
using KanbanLite.Boards.Domain.Enums;
using KanbanLite.Boards.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace KanbanLite.Boards.Infrastructure.Data.Repositorys;

public class BoardRepository(
    BoardsDbContext context
    ) : IBoardRepository
{
    public async Task AddAsync(
        Board board,
        CancellationToken cancellation = default
        )
    {
        await context.Boards.AddAsync(
            board,
            cancellation
        );
    }

    public async Task<Board?> FindById(
        Guid id,
        bool includeLists = false,
        bool includeMembers = false,
        BoardStatus? boardStatus = null,
        CancellationToken cancellation = default
        )
    {
        var query = BuildQuery(
                includeLists,
                includeMembers,
                boardStatus,
                false
            );

        return await query.FirstOrDefaultAsync(
            x => x.Id == id, 
            cancellation
            );
    }

    public async Task<Board?> FindByIdWithUserId(
        Guid boardId, 
        Guid userId,
        bool isTracking,
        IEnumerable<BoardRole>? roles = null, 
        bool includeLists = false, 
        bool includeMembers = false, 
        BoardStatus? boardStatus = null, 
        CancellationToken cancellation = default
        )
    {
        var allowedRoles = (roles ?? [
            BoardRole.Owner, BoardRole.Admin,
            BoardRole.Viewer, BoardRole.Editor
            ]).ToArray();

        var query = BuildQuery(
                includeLists,
                includeMembers,
                boardStatus,
                isTracking
            );

        query = query.Where(x =>
            x.Members.Any(m => m.UserId == userId && allowedRoles.Contains(m.Role)));

        return await query.FirstOrDefaultAsync(
            x => x.Id == boardId,
                cancellation
        );
    }

    public async Task<Board?> FindByTitle(
        Guid userId,
        string title,
        Guid? organizationId = null,
        IEnumerable<BoardRole>? roles = null,
        bool includeLists = false,
        bool includeMembers = false,
        BoardStatus? boardStatus = null,
        CancellationToken cancellation = default
    )
    {
        var allowedRoles = (roles ?? [BoardRole.Owner, BoardRole.Admin]).ToArray();

        var query = BuildQuery(
                includeLists,
                includeMembers,
                boardStatus,
                false
            );

        query = query
            .Where(x => x.OrganizationId == organizationId);

        query = query.Where(x =>
            x.Members.Any(m => m.UserId == userId && allowedRoles.Contains(m.Role)));

        return await query.FirstOrDefaultAsync(
            x => x.Title.ToLower() == title.ToLower(),
                cancellation
        );
    }

    public Task<List<Board>> GetList(
        Guid userId,
        bool includeLists = false,
        bool includeMembers = false,
        BoardStatus? boardStatus = null,
        CancellationToken cancellation = default
        )
    {
        var query = BuildQuery(
                includeLists,
                includeMembers,
                boardStatus,
                true
            );

        query = query.Where(x => x.Members.Any(x => x.UserId == userId));

        return query.ToListAsync(cancellation);
    }

    private IQueryable<Board> BuildQuery(
        bool includeLists = false,
        bool includeMembers = false,
        BoardStatus? boardStatus = null,
        bool asNoTracking = true)
    {
        IQueryable<Board> query = context.Boards;

        if (asNoTracking)
            query = query.AsNoTracking();

        if (includeLists)
            query = query.Include(x => x.BoardLists);

        if (includeMembers)
            query = query.Include(x => x.Members);

        if (includeLists && includeMembers)
            query = query.AsSplitQuery();

        if (boardStatus.HasValue)
            query = query.Where(x => x.Status == boardStatus.Value);

        return query;
    }

}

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
        var query = context.Boards.AsQueryable();

        if (includeLists)        
            query = query.Include(x => x.BoardLists);
        
        if(includeMembers)        
            query = query.Include(x => x.Members );

        if (boardStatus.HasValue)
            query = query.Where(x => x.Status == boardStatus.Value);


        return await query.FirstOrDefaultAsync(
            x => x.Id == id, 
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
        var allowRoles = roles ?? [BoardRole.Owner, BoardRole.Admin];

        var query = context.Boards
            .Where(x => x.OrganizationId == organizationId);

        if (roles != null)
        {
            query = query.Where(x =>
                x.Members.Any(m =>
                    m.UserId == userId &&
                    roles.Contains(m.Role)
                )
            );
        }

        if (includeLists)
            query = query.Include(x => x.BoardLists);

        if (includeMembers)
            query = query.Include(x => x.Members);

        if (boardStatus.HasValue)
            query = query.Where(x => x.Status == boardStatus.Value);

        return await query.FirstOrDefaultAsync(
            x => x.Title.ToLower() == title.ToLower(),
            cancellation
        );
    }

    public Task<List<Board>> GetList(
        bool includeLists = false,
        bool includeMembers = false,
        BoardStatus? boardStatus = null,
        CancellationToken cancellation = default
        )
    {
        var query = context.Boards.AsQueryable();

        if (includeLists)
            query = query.Include(x => x.BoardLists);

        if (includeMembers)
            query = query.Include(x => x.Members);

        if (boardStatus.HasValue)
            query = query.Where(x => x.Status == boardStatus.Value);

        return query.ToListAsync();
    }

}

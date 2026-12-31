

using KanbanLite.Boards.Application.DTOs.BoardList.Responses;
using KanbanLite.Boards.Application.Interfaces.Repositorys;
using KanbanLite.Boards.Application.Mappers.BoardListMappers;

namespace KanbanLite.Boards.Application.UseCases.BoardListUseCases.Gets;

public class ListBoardListsUseCase(
    IBoardListRepository boardListRepository
    )
{

    public async Task<IReadOnlyList<BoardListResponse>> ExecuteAsync(
        Guid boardId,
        CancellationToken cancellation,
        bool includeArchived = false,
        bool includeDeleted = false
        )
    {
        var lists = await boardListRepository.GetList(
            boardId,
            includeArchived,
            includeDeleted, 
            cancellation
            );

        return [..lists.Select(x => x.ToResponse())];
    }
}


using KanbanLite.Boards.Application.DTOs.Board.Responses;
using KanbanLite.Boards.Application.Interfaces.Repositorys;
using KanbanLite.Boards.Application.Mappers.BoardMappers;
using KanbanLite.Boards.Domain.Enums;

namespace KanbanLite.Boards.Application.UseCases.BoardUseCases.Gets;

public class ListBoardsUseCase(
    IBoardRepository boardRepository
    )
{

    public async Task<IReadOnlyList<BoardResponse>> ExecuteAsync(
        Guid userId,
        bool includeLists = false,
        bool includeMembers = false,
        BoardStatus? boardStatus = null,
        CancellationToken cancellation = default
        )
    {
        var boards = await boardRepository.GetList(
            userId,
            includeLists,
            includeMembers,
            boardStatus,
            cancellation
            );

        return [..boards.Select(x => x.ToResponse())];
    }
}

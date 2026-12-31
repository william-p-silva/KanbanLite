

using KanbanLite.Boards.Application.DTOs.BoardList.Responses;
using KanbanLite.Boards.Application.Interfaces.Repositorys;
using KanbanLite.Boards.Application.Mappers.BoardListMappers;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Boards.Application.UseCases.BoardListUseCases.Gets;

public class ListBoardListsUseCase(
    IBoardListRepository boardListRepository,
    IBoardRepository boardRepository
    )
{

    public async Task<IReadOnlyList<BoardListResponse>> ExecuteAsync(
        Guid boardId,
        Guid userId,
        CancellationToken cancellation,
        bool includeArchived = false,
        bool includeDeleted = false
        )
    {
        var board = await boardRepository.FindByIdWithUserId(
            boardId,
            userId,
            false,
            null,
            includeLists: false,
            false,
            Domain.Enums.BoardStatus.Active,
            cancellation
            ) ?? throw new NotFoundException(
                "The board not found.", code: "Boards.BoardList.List.Board");


        var lists = await boardListRepository.GetList(
            boardId,
            includeArchived,
            includeDeleted, 
            cancellation
            );

        return [..lists.Select(x => x.ToResponse())];
    }
}

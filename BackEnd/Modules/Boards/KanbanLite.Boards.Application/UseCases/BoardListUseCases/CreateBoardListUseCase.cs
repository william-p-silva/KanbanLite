

using KanbanLite.Boards.Application.Constants.UseCasesErrorCodes.BoardListError;
using KanbanLite.Boards.Application.DTOs.BoardList.Requests;
using KanbanLite.Boards.Application.DTOs.BoardList.Responses;
using KanbanLite.Boards.Application.Interfaces.Repositorys;
using KanbanLite.Boards.Application.Mappers.BoardListMappers;
using KanbanLite.Boards.Domain.Entity;
using KanbanLite.Boards.Domain.Enums;
using KanbanLite.Identity.PublicApi.Contracts;
using KanbanLite.Identity.PublicApi.Enums;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Boards.Application.UseCases.BoardListUseCases;

public class CreateBoardListUseCase(
    IBoardRepository boardRepository,
    IBoardListRepository boardListRepository,
    IUserPublicApi userPublicApi,
    IUnitOfWork unitOfWork
    )
{
    public async Task<BoardListResponse> ExecuteAsync(
        Guid userId,
        CreateBoardListRequest request,

        CancellationToken cancellation
        )
    {
        var board = await boardRepository.FindById(
            request.BoardId,
            true,
            true,
            null,
            cancellation
            ) ?? throw new NotFoundException(
                    "The board not found.",
                    code: CreateBoardListErrorCodes.Create.BoardId
                    );

        var user = await userPublicApi.FindUserById(
            userId,
            StatusPublic.Active,
            cancellation
            ) ?? throw new NotFoundException(
                "The user not found.",
                code: CreateBoardListErrorCodes.Create.UserId
                );

        var listExist = await boardListRepository.FindByTitle(
            request.BoardId,
            request.Title,
            false,
            false,
            cancellation
            );

        if (listExist is not null)
            throw new BusinessRuleException(
                "The list already exist.",
                code: CreateBoardListErrorCodes.Create.Title
                );

        board.EnsureCanCreateList(user.Id);

        var newList = BoardList.Create(
            request.BoardId,
            request.Title,
            request.Description,
            request.Position,
            request.Color
            );

        await boardListRepository.AddAsync(newList, cancellation);

        await unitOfWork.CommitAsync(cancellation);

        return newList.ToResponse();
    }

}

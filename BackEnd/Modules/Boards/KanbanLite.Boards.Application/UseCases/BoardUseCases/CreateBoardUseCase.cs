
using KanbanLite.Boards.Application.Constants.UseCasesErrorCodes.BoardError;
using KanbanLite.Boards.Application.DTOs.Board.Requests;
using KanbanLite.Boards.Application.DTOs.Board.Responses;
using KanbanLite.Boards.Application.Interfaces.Repositorys;
using KanbanLite.Boards.Application.Mappers.BoardMappers;
using KanbanLite.Boards.Domain.Entity;
using KanbanLite.Boards.Domain.Enums;
using KanbanLite.Identity.PublicApi.Contracts;
using KanbanLite.Identity.PublicApi.DTOs.Response;
using KanbanLite.Identity.PublicApi.Enums;
using KanbanLite.Organizations.PublicApi.DTOs.Organization.Responses;
using KanbanLite.Organizations.PublicApi.Enums.Organization;
using KanbanLite.Organizations.PublicApi.Interfaces;
using KanbanLite.SharedKernel.Exceptions;


namespace KanbanLite.Boards.Application.UseCases.BoardUseCases;

public sealed class CreateBoardUseCase(
    IOrganizationContract organizationContract,
    IUserPublicApi userPublic,
    IBoardRepository boardRepository,
    IUnitOfWork unitOfWork
    )
{
    public async Task<BoardResponse> ExecuteAsync(
        Guid userId,
        CreateBoardRequest request, 
        CancellationToken cancellation
        )
    {
        var org = await VerifyOrganization(
            request.OrganizationId, cancellation);

        var user = await VerifyUser(userId, cancellation);

        if(org != null)
        {
            if (org.Owner?.UserId != user.Id)
                throw new InvalidStateException(
                    "The user is not the owner of the organization. Therefore, they cannot create a board.",
                    code: CreateBoardErrorCodes.OwnerID
                    );
        }

        var boardExist = await boardRepository.FindByTitle(
                userId: user.Id,
                title: request.Title,
                organizationId: org?.Id,
                [BoardRole.Owner],
                includeMembers: false,
                includeLists: false,
                boardStatus: BoardStatus.Active,
                cancellation: cancellation
            );

        if (boardExist != null)
            throw new BusinessRuleException("The title board already exists.",
                code: CreateBoardErrorCodes.Title
                );

        var board = Board.Create(
            user.Id,
            org?.Id,
            request.Title,
            request.Description,
            request.CoverColor,
            request.Visibility
            );

        await boardRepository.AddAsync(board, cancellation);

        await unitOfWork.CommitAsync(cancellation);

        return board.ToResponse();
    }


    private async Task<OrganizationPublicResponse?> VerifyOrganization(
        Guid? orgId, 
        CancellationToken cancellation
        )
    {
        if (orgId != null)
        {
            var org = await organizationContract.FindById(
                id: orgId.Value,
                incluedMembers: true,
                OrganizationStatusPublic.Active,
                cancellation
                );

            return org ?? throw new NotFoundException("The organization with the provided ID was not found.",
                    code: CreateBoardErrorCodes.OrganizationId
                    );
        }
        return null;
    }

    private async Task<UserPublicResponse> VerifyUser(
        Guid id,
        CancellationToken cancellation
        )
    {
        var user = await userPublic.FindUserById(
            id,  StatusPublic.Active, cancellation)
                ?? throw new NotFoundException("The user with provided ID was not found.",
                    code: CreateBoardErrorCodes.UserId
                    );

        return user;
    }
}

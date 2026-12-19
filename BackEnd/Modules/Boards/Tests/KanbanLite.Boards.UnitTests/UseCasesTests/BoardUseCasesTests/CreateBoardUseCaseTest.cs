

using KanbanLite.Boards.Application.Interfaces.Repositorys;
using KanbanLite.Boards.Application.UseCases.BoardUseCases;
using KanbanLite.Boards.Domain.Entity;
using KanbanLite.Boards.Domain.Enums;
using KanbanLite.Boards.UnitTests.Fixtures.BoardFixtures;
using KanbanLite.Identity.PublicApi.Contracts;
using KanbanLite.Identity.PublicApi.Enums;
using KanbanLite.Organizations.PublicApi.DTOs.OrganizationMember;
using KanbanLite.Organizations.PublicApi.Enums.Organization;
using KanbanLite.Organizations.PublicApi.Enums.OrganizationMember;
using KanbanLite.Organizations.PublicApi.Interfaces;
using KanbanLite.SharedKernel.Enums;
using Moq;

namespace KanbanLite.Boards.UnitTests.UseCasesTests.BoardUseCasesTests;

public class CreateBoardUseCaseTest
{
    private readonly Mock<IBoardRepository> boardRepository = new();
    private readonly Mock<IUnitOfWork> unitOfWork = new();
    private readonly Mock<IOrganizationContract> organizationContract = new();
    private readonly Mock<IUserPublicApi> userPublicApi = new();

    private readonly CreateBoardUseCase _createBoardUseCase;

    public CreateBoardUseCaseTest()
    {
        _createBoardUseCase = new CreateBoardUseCase(
                organizationContract.Object,
                userPublicApi.Object,
                boardRepository.Object,
                unitOfWork.Object
            );
    }

    [Fact]
    public async Task Create_ValidData_ShouldBoardResponse()
    {
        var organizationId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var request = BoardFixtureDTOs.Requests.CreateBoardRequest(
            organizationId,
            "Teste de board",
            "Descrição para teste valido",
            Color.Green,
            BoardVisibility.Public);

        var owner = BoardFixtureDTOs.Responses.Organizations.PublicMemberResponse(
              Guid.NewGuid(),
              organizationId,
              userId,
              OrganizationRolePublic.Owner,
              OrganizationMemberStatusPublic.Active,
              isFavorite: false);

        var organization = BoardFixtureDTOs.Responses.Organizations.PublicResponse(
            organizationId,
            "Organização Teste",
            "Descrição da organização",
            "Active",
            owner,
            [owner]);

        var user = BoardFixtureDTOs.Responses.User.PublicResponseApi(
            userId,
            "Usuário Teste",
            "usuario.teste@kanbanlite.local",
            UserPublicRole.User,
            StatusPublic.Active,
            "https://example.com/avatar.png",
            DateTime.UtcNow.AddDays(-7));

        organizationContract
            .Setup(x => x.FindById(
                organizationId, true, 
                OrganizationStatusPublic.Active,
                It.IsAny<CancellationToken>()
                ))
            .ReturnsAsync(organization);

        userPublicApi
            .Setup(x => x.FindUserById(
                userId, 
                StatusPublic.Active,
                It.IsAny<CancellationToken>()
                ))
            .ReturnsAsync(user);

        boardRepository
            .Setup(x => x.FindByTitle(
                user.Id,
                request.Title,
                organization.Id,
                It.Is<IEnumerable<BoardRole>?>(r => r != null && r.Contains(BoardRole.Owner)),
                false, // includeLists
                false, // includeMembers
                BoardStatus.Active,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Board?)null);

        unitOfWork
            .Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var result = await _createBoardUseCase.ExecuteAsync(user.Id, request, CancellationToken.None);

        Assert.Equal(request.Title, result.Title);
        Assert.Equal(request.Description, result.Description);
        Assert.Equal(request.OrganizationId, result.OrganizationId);
        Assert.Equal(request.CoverColor.ToString(), result.CoverColor);
        Assert.Equal(request.Visibility.ToString(), result.Visibility);

        Assert.NotNull(result.Owner);
        Assert.Equal(user.Id, result.Owner.UserId);
        Assert.Equal(owner.Role.ToString(), result.Owner.Role);
        Assert.Equal(owner.UserId, result.Owner.UserId);

        Assert.Empty(result.Members);

        organizationContract.Verify(
            x => x.FindById(
                It.IsAny<Guid>(),
                It.IsAny<bool>(),
                It.IsAny<OrganizationStatusPublic?>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        userPublicApi.Verify(
            x => x.FindUserById(
                It.IsAny<Guid>(),
                It.IsAny<StatusPublic?>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        boardRepository.Verify(
            x => x.FindByTitle(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<Guid?>(),
                It.IsAny<IEnumerable<BoardRole>?>(),
                It.IsAny<bool>(),
                It.IsAny<bool>(),
                It.IsAny<BoardStatus?>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        boardRepository.Verify(x => x.AddAsync(
            It.IsAny<Board>(),
            It.IsAny<CancellationToken>()
            ));

        unitOfWork.Verify(
            x => x.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Once);

        organizationContract.VerifyNoOtherCalls();

        unitOfWork.VerifyNoOtherCalls();

        userPublicApi.VerifyNoOtherCalls();

        boardRepository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Create_WithoutOrganization_ShouldReturnBoardResponse()
    {
        var userId = Guid.NewGuid();

        var request = BoardFixtureDTOs.Requests.CreateBoardRequest(
            null,
            "Board pessoal",
            "Descrição para board sem organização",
            Color.Blue,
            BoardVisibility.Private);

        var user = BoardFixtureDTOs.Responses.User.PublicResponseApi(
            userId,
            "Usuário Teste",
            "usuario.teste@kanbanlite.local",
            UserPublicRole.User,
            StatusPublic.Active,
            "https://example.com/avatar.png",
            DateTime.UtcNow.AddDays(-7));

        userPublicApi
            .Setup(x => x.FindUserById(
                userId,
                StatusPublic.Active,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        boardRepository
            .Setup(x => x.FindByTitle(
                user.Id,
                request.Title,
                null,
                It.Is<IEnumerable<BoardRole>?>(r => r != null && r.Contains(BoardRole.Owner)),
                false, // includeLists
                false, // includeMembers
                BoardStatus.Active,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Board?)null);

        unitOfWork
            .Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var result = await _createBoardUseCase.ExecuteAsync(user.Id, request, CancellationToken.None);

        Assert.Equal(request.Title, result.Title);
        Assert.Equal(request.Description, result.Description);
        Assert.Null(result.OrganizationId);
        Assert.Equal(request.CoverColor.ToString(), result.CoverColor);
        Assert.Equal(request.Visibility.ToString(), result.Visibility);

        Assert.NotNull(result.Owner);
        Assert.Equal(user.Id, result.Owner.UserId);

        Assert.Empty(result.Members);

        organizationContract.Verify(
            x => x.FindById(
                It.IsAny<Guid>(),
                It.IsAny<bool>(),
                It.IsAny<OrganizationStatusPublic?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        userPublicApi.Verify(
            x => x.FindUserById(
                It.IsAny<Guid>(),
                It.IsAny<StatusPublic?>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        boardRepository.Verify(
            x => x.FindByTitle(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<Guid?>(),
                It.IsAny<IEnumerable<BoardRole>?>(),
                It.IsAny<bool>(),
                It.IsAny<bool>(),
                It.IsAny<BoardStatus?>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        boardRepository.Verify(
            x => x.AddAsync(
                It.IsAny<Board>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        unitOfWork.Verify(
            x => x.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Once);

        organizationContract.VerifyNoOtherCalls();
        userPublicApi.VerifyNoOtherCalls();
        boardRepository.VerifyNoOtherCalls();
        unitOfWork.VerifyNoOtherCalls();
    }
}

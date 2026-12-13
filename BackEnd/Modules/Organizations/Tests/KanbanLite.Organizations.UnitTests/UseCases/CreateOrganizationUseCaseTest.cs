
using KanbanLite.Identity.PublicApi.Contracts;
using KanbanLite.Identity.PublicApi.DTOs.Response;
using KanbanLite.Identity.PublicApi.Enums;
using KanbanLite.Organizations.Application.DTOs.Organization.Requests;
using KanbanLite.Organizations.Application.Interfaces.Repositorys;
using KanbanLite.Organizations.Application.UseCases.OrganizationUseCases;
using KanbanLite.Organizations.Domain.Entity;
using Moq;
using System.Timers;

namespace KanbanLite.Organizations.UnitTests.UseCases;

public sealed class CreateOrganizationUseCaseTest
{
    private readonly Mock<IOrganizationRepository> _organizationRepository;
    private readonly Mock<IUserPublicApi> _userPublicApi;
    private readonly Mock<IUnitOfWork> _unitOfWork;

    private readonly CreateOrganizationUseCase _useCase;

    public CreateOrganizationUseCaseTest()
    {
        _organizationRepository = new Mock<IOrganizationRepository>();
        _userPublicApi = new Mock<IUserPublicApi>();
        _unitOfWork = new Mock<IUnitOfWork>();

        _useCase = new CreateOrganizationUseCase(
            _organizationRepository.Object,
            _userPublicApi.Object,
            _unitOfWork.Object
        );
    }

    [Fact]
    public async Task ExecuteAsync_ShouldCreateOrganization_WhenDataIsValid()
    {
        // Arrange
        var userId = Guid.NewGuid();

        var request = new CreateOrganizationRequest
        {
            Title = "Gamenade",
            Description = "Organização para desenvolvimento de projetos."
        };

        var user = new UserPublicResponse {
                Id = Guid.NewGuid(),
                Name = "nome",
                Email ="email",
                Role = UserPublicRole.User,
                Status = StatusPublic.Active,
                AvatarUrl = "sjahbdegfhbdsg",
                CreatedAt = DateTime.UtcNow
            };

        _userPublicApi
            .Setup(x => x.FindUserById(
                userId,
                StatusPublic.Active,
                It.IsAny<CancellationToken>()
            ))
            .ReturnsAsync(user);

        _organizationRepository
            .Setup(x => x.FindByTitle(
                request.Title,
                null,
                It.IsAny<CancellationToken>()
            ))
            .ReturnsAsync((Organization?)null);

        // Act
        var result = await _useCase.ExecuteAsync(
            userId,
            request,
            CancellationToken.None
        );

        // Assert
        Assert.NotNull(result);
        Assert.Equal(request.Title, result.Title);
        Assert.Equal(request.Description, result.Description);
        Assert.Equal(user.Id, result.Owner?.UserId);

        _organizationRepository.Verify(
            x => x.AddAsync(
                It.IsAny<Organization>(),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        _unitOfWork.Verify(
            x => x.CommitAsync(
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        _userPublicApi.Verify(

            x => x.FindUserById(
                    It.IsAny<Guid>(),
                    It.IsAny<StatusPublic>(),
                    It.IsAny<CancellationToken>()
                ), Times.Once
            );
    }
}

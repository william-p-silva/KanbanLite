
using KanbanLite.Identity.Application.Interfaces.Repository;
using KanbanLite.Identity.Application.Interfaces.Security;
using KanbanLite.Identity.Application.UseCases;
using KanbanLite.Identity.Domain.Entity;
using KanbanLite.Identity.Domain.Enums;
using KanbanLite.Identity.UnitTests.Fixtures;
using KanbanLite.SharedKernel.ValueObjects;
using Moq;

namespace KanbanLite.Identity.UnitTests.UseCases;

public class RegisterUseCaseTest
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Theory]
    [InlineData("William José", "william@gmail.com", "123456789", SystemRole.User)]
    public async Task Register_WithValidData_ShouldUserResponse(
        string name, 
        string email, 
        string password,
        SystemRole role)
    {
        var request = UserFixture.CreateRequestRegister(name, email, password, role);

        var emailvo = Email.Create(request.Email);
        _userRepository.Setup(x => x.FindByEmailAsync(emailvo)).ReturnsAsync((User?) null);

        _passwordHasher.Setup(x => x.GenerateHash(request.Password))
            .Returns("$2b$11$XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");

        var useCase = new RegisterUseCase(
            _userRepository.Object,
            _passwordHasher.Object,
            _unitOfWork.Object
            );

        await useCase.ExecuteAsync(request, It.IsAny<CancellationToken>());

        _userRepository.Verify(x => x.FindByEmailAsync(It.IsAny<Email>()), Times.Once);
        _passwordHasher.Verify(x => x.GenerateHash(It.IsAny<string>()), Times.Once);
    }
}

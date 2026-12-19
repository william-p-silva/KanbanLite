

using KanbanLite.Identity.Domain.Entity;
using KanbanLite.Identity.Domain.Enums;
using KanbanLite.SharedKernel.Exceptions;


namespace KanbanLite.Identity.UnitTests.Domain;

public sealed class CreateUserTest
{
    [Theory]
    [InlineData("William José", "william@gmail.com")]
    [InlineData("Cicero Pereida", "cicero@gmail.com")]
    [InlineData("Vera Lucia", "vera@gmail.com")]
    [InlineData("Maria Heloisa", "maria@gmail.com")]
    public void Success_ValidData(string name, string email)
    {
        SystemRole role = SystemRole.User;
        var password = "$2b$11$XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX";

        var user = User.Create(name, email, role, password);

        Assert.Equal(name, user.Name.Value);
        Assert.Equal(email, user.Email.Value);
        Assert.Equal(role, user.SystemRole);
        Assert.Equal(password, user.PasswordHash);
    }

    [Theory]
    [InlineData("")]
    [InlineData("123456")]
    [InlineData("XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX")]
    [InlineData("$2b$11$INVALID")]
    public void Create_WithInvalidPasswordHash_ShouldThrowException(string passwordHash)
    {
        // Arrange
        var name = "William José";
        var email = "william@gmail.com";
        var role = SystemRole.User;

        // Act
        var exception = Assert.Throws<BusinessRuleException>(() =>
            User.Create(name, email, role, passwordHash));

        // Assert
        Assert.Equal("Identity.User.Create.Password", exception.Code);
    }

    [Theory]
    [InlineData("")]
    [InlineData("william.com")]
    [InlineData("williamcom")]
    [InlineData("@gmail.com")]
    public void Create_WithInvalidEmail_ShouldThrowException(string email)
    {
        var name = "William José";
        SystemRole role = SystemRole.User;
        var passwordHash = "$2b$11$XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX";

        var exception = Assert.Throws<BusinessRuleException>(() =>
            User.Create(name, email, role, passwordHash));

        Assert.Equal("Shared.Email.Create.Value", exception.Code);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("william")]
    [InlineData("wi")]
    [InlineData("william 16")]
    public void Create_WhithInvalidName_ShouldThrowException(string name)
    {
        var email = "william@gmail.com";
        SystemRole role = SystemRole.User;
        var passwordHash = "$2b$11$XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX";

        var exception = Assert.Throws<BusinessRuleException>(() =>
            User.Create(name, email, role, passwordHash));

        Assert.Equal("Identity.Name.Create.Value", exception.Code);
    }
}


using KanbanLite.Organizations.Domain.Entity;
using KanbanLite.Organizations.Domain.Enums;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Organizations.UnitTests.Domain.OrganizationTests;

public sealed class CreateOrganizationTest
{
    [Fact]
    public void Create_WithValidData_ShouldCreateOrganization()
    {
        // Arrange
        var title = "KanbanLite";
        var description = "Organização para gerenciamento de projetos.";
        var userId = Guid.NewGuid();

        // Act
        var org = Organization.Create(title, description, userId);

        // Assert
        Assert.NotEqual(Guid.Empty, org.Id);
        Assert.Equal(title, org.Title);
        Assert.Equal(description, org.Description);
        Assert.Equal(OrganizationStatus.Active, org.Status);
        Assert.Null(org.DeletedAt);

        Assert.Single(org.Members);
        Assert.Empty(org.Invitations);

        var owner = org.Members.First();

        Assert.Equal(userId, owner.UserId);
        Assert.Equal(OrganizationRole.Owner, owner.Role);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyTitle_ShouldThrowException(string? title)
    {
        // Arrange
        var description = "Descrição válida";
        var userId = Guid.NewGuid();

        // Act
        var act = () => Organization.Create(title!, description, userId);

        // Assert
        Assert.Throws<InvalidStateException>(act);
    }

    [Theory]
    [InlineData("AB")]
    [InlineData(" A ")]
    public void Create_WithTitleLessThan3Characters_ShouldThrowException(string title)
    {
        // Arrange
        var description = "Descrição válida";
        var userId = Guid.NewGuid();

        // Act
        var act = () => Organization.Create(title, description, userId);

        // Assert
        Assert.Throws<InvalidStateException>(act);
    }

    [Fact]
    public void Create_WithTitleGreaterThan150Characters_ShouldThrowException()
    {
        // Arrange
        var title = new string('A', 151);
        var description = "Descrição válida";
        var userId = Guid.NewGuid();

        // Act
        var act = () => Organization.Create(title, description, userId);

        // Assert
        Assert.Throws<InvalidStateException>(act);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyDescription_ShouldThrowException(string? description)
    {
        // Arrange
        var title = "KanbanLite";
        var userId = Guid.NewGuid();

        // Act
        var act = () => Organization.Create(title, description!, userId);

        // Assert
        Assert.Throws<InvalidStateException>(act);
    }

    [Theory]
    [InlineData("AB")]
    [InlineData(" A ")]
    public void Create_WithDescriptionLessThan3Characters_ShouldThrowException(string description)
    {
        // Arrange
        var title = "KanbanLite";
        var userId = Guid.NewGuid();

        // Act
        var act = () => Organization.Create(title, description, userId);

        // Assert
        Assert.Throws<InvalidStateException>(act);
    }

    [Fact]
    public void Create_WithDescriptionGreaterThan1000Characters_ShouldThrowException()
    {
        // Arrange
        var title = "KanbanLite";
        var description = new string('A', 1001);
        var userId = Guid.NewGuid();

        // Act
        var act = () => Organization.Create(title, description, userId);

        // Assert
        Assert.Throws<InvalidStateException>(act);
    }
}

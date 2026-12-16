
using KanbanLite.Boards.Domain.Entity;
using KanbanLite.Boards.Domain.Enums;
using KanbanLite.SharedKernel.Enums;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Boards.UnitTests.Domain.BoardTests;

public class BoardCreateTest
{
    [Theory]
    [InlineData(true, "title", "descrição", Color.Red, BoardVisibility.Public)]
    [InlineData(false, "title", "descrição", Color.Blue, BoardVisibility.Private)]
    [InlineData(false, "tite", "descrição", Color.Green, BoardVisibility.Organization)]
    public void Create_ValidData_ShouldBoardWithOwnerMember(
        bool isOrgId,
        string title,
        string description,
        Color coverColor,
        BoardVisibility visibility)
    {
        // Arrange
        Guid? orgId = null;

        if (isOrgId)
            orgId = Guid.NewGuid();

        var ownerId = Guid.NewGuid();

        // Act
        var board = Board.Create(
            ownerId: ownerId,
            organizationId: orgId,
            title: title,
            description: description,
            coverColor: coverColor,
            visibility: visibility
        );

        // Assert
        Assert.NotEqual(Guid.Empty, board.Id);
        Assert.Equal(title, board.Title);
        Assert.Equal(description, board.Description);
        Assert.Equal(coverColor, board.CoverColor);
        Assert.Equal(visibility, board.Visibility);
        Assert.Equal(orgId, board.OrganizationId);
        Assert.Equal(BoardStatus.Active, board.Status);

        Assert.NotEmpty(board.Members);

        var owner = board.Members.FirstOrDefault(
            x => x.Role == BoardRole.Owner);

        Assert.NotNull(owner);
        Assert.Equal(BoardRole.Owner, owner.Role);
        Assert.Equal(ownerId, owner.UserId);
        Assert.Equal(board.Id, owner.BoardId);
        Assert.False(owner.IsFavorite);
    }

    // TITLE VALIDATIONS

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyTitle_ShouldThrowInvalidStateException(
        string title)
    {
        // Arrange
        var ownerId = Guid.NewGuid();

        // Act
        var exception = Assert.Throws<InvalidStateException>(() =>
            Board.Create(
                ownerId,
                null,
                title,
                "Descrição válida",
                Color.Red,
                BoardVisibility.Public
            )
        );

        // Assert
        Assert.Equal(
            "Title board cannot be null or empty.",
            exception.Message
        );

        Assert.Equal(
            "Boards.Board.Create.Title",
            exception.Code
        );
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(151)]
    [InlineData(200)]
    public void Create_WithInvalidTitleLength_ShouldThrowBusinessRuleException(
        int length)
    {
        // Arrange
        var title = new string('A', length);

        // Act
        var exception = Assert.Throws<BusinessRuleException>(() =>
            Board.Create(
                Guid.NewGuid(),
                null,
                title,
                "Descrição válida",
                Color.Red,
                BoardVisibility.Public
            )
        );

        // Assert
        Assert.Equal(
            "Title must be beetwen 4 and 150 characters long.",
            exception.Message
        );

        Assert.Equal(
            "Boards.Board.Create.Title",
            exception.Code
        );
    }

    // DESCRIPTION VALIDATIONS

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyDescription_ShouldThrowInvalidStateException(
        string description)
    {
        // Arrange
        var ownerId = Guid.NewGuid();

        // Act
        var exception = Assert.Throws<InvalidStateException>(() =>
            Board.Create(
                ownerId,
                null,
                "Título válido",
                description,
                Color.Red,
                BoardVisibility.Public
            )
        );

        // Assert
        Assert.Equal(
            "Description cannot be null or empty.",
            exception.Message
        );

        Assert.Equal(
            "Boards.Board.Create.Description",
            exception.Code
        );
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(1001)]
    [InlineData(1500)]
    public void Create_WithInvalidDescriptionLength_ShouldThrowBusinessRuleException(
        int length)
    {
        // Arrange
        var description = new string('A', length);

        // Act
        var exception = Assert.Throws<BusinessRuleException>(() =>
            Board.Create(
                Guid.NewGuid(),
                null,
                "Título válido",
                description,
                Color.Red,
                BoardVisibility.Public
            )
        );

        // Assert
        Assert.Equal(
            "Description must be beetwen 4 and 1000 characters long.",
            exception.Message
        );

        Assert.Equal(
            "Boards.Board.Create.Description",
            exception.Code
        );
    }

    // ORGANIZATION ID VALIDATION

    [Fact]
    public void Create_WithEmptyOrganizationId_ShouldThrowBusinessRuleException()
    {
        // Arrange
        var organizationId = Guid.Empty;

        // Act
        var exception = Assert.Throws<BusinessRuleException>(() =>
            Board.Create(
                Guid.NewGuid(),
                organizationId,
                "Título válido",
                "Descrição válida",
                Color.Red,
                BoardVisibility.Public
            )
        );

        // Assert
        Assert.Equal(
            "The organization ID cannot be empty. If it is not an organization, set it to null.",
            exception.Message
        );

        Assert.Equal(
            "Boards.Board.Create.OrganizationId",
            exception.Code
        );
    }

    // COLOR ENUM VALIDATION

    [Fact]
    public void Create_WithInvalidCoverColor_ShouldThrowBusinessRuleException()
    {
        // Arrange
        var invalidColor = (Color)999;

        // Act
        var exception = Assert.Throws<BusinessRuleException>(() =>
            Board.Create(
                Guid.NewGuid(),
                null,
                "Título válido",
                "Descrição válida",
                invalidColor,
                BoardVisibility.Public
            )
        );

        // Assert
        Assert.Equal("The board color is invalid.", exception.Message);
        Assert.Equal("Boards.Board.Create.CoverColor", exception.Code);
    }

    // VISIBILITY ENUM VALIDATION

    [Fact]
    public void Create_WithInvalidVisibility_ShouldThrowBusinessRuleException()
    {
        // Arrange
        var invalidVisibility = (BoardVisibility)999;

        // Act
        var exception = Assert.Throws<BusinessRuleException>(() =>
            Board.Create(
                Guid.NewGuid(),
                null,
                "Título válido",
                "Descrição válida",
                Color.Red,
                invalidVisibility
            )
        );

        // Assert
        Assert.Equal("The board visibility is invalid.", exception.Message);
        Assert.Equal("Boards.Board.Create.Visibility", exception.Code);
    }

    // OWNER VALIDATION

    [Fact]
    public void Create_WithEmptyOwnerId_ShouldThrowBusinessRuleException()
    {
        // Arrange
        var ownerId = Guid.Empty;

        // Act
        var exception = Assert.Throws<BusinessRuleException>(() =>
            Board.Create(
                ownerId,
                null,
                "Título válido",
                "Descrição válida",
                Color.Red,
                BoardVisibility.Public
            )
        );

        // Assert
        Assert.Equal("The user id cannot empty.", exception.Message);
        Assert.Equal("Boards.BoardMember.Create.UserId", exception.Code);
    }


    [Fact]
    public void Create_WithBoundaryLengths_ShouldCreateBoard()
    {
        // Arrange
        var title = new string('A', 150);
        var description = new string('B', 1000);

        // Act
        var board = Board.Create(
            Guid.NewGuid(),
            null,
            title,
            description,
            Color.Red,
            BoardVisibility.Public
        );

        // Assert
        Assert.Equal(150, board.Title.Length);
        Assert.Equal(1000, board.Description.Length);
    }

}

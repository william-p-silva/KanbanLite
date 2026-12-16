
using KanbanLite.Boards.Domain.Entity;
using KanbanLite.Boards.Domain.Enums;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Boards.UnitTests.Domain.BoardTests.BoardMemberTests;

public class BoardMemberCreateTest
{
    [Fact]
    public void Create_WithValidData_ShouldCreateBoardMember()
    {
        // Arrange
        var boardId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var role = BoardRole.Editor;

        // Act
        var boardMember = BoardMember.Create(
            boardId,
            userId,
            role
        );

        // Assert
        Assert.NotNull(boardMember);
        Assert.NotEqual(Guid.Empty, boardMember.Id);
        Assert.Equal(boardId, boardMember.BoardId);
        Assert.Equal(userId, boardMember.UserId);
        Assert.Equal(role, boardMember.Role);
        Assert.False(boardMember.IsFavorite);
        Assert.Null(boardMember.DeletedAt);
    }

    [Fact]
    public void Create_WithEmptyBoardId_ShouldThrowBusinessRuleException()
    {
        // Arrange
        var boardId = Guid.Empty;
        var userId = Guid.NewGuid();
        var role = BoardRole.Viewer;

        // Act
        var exception = Assert.Throws<BusinessRuleException>(() =>
            BoardMember.Create(boardId, userId, role)
        );

        // Assert
        Assert.Equal("The board id cannot empty.", exception.Message);
        Assert.Equal("Boards.BoardMember.Create.BoardId", exception.Code);
    }

    [Fact]
    public void Create_WithEmptyUserId_ShouldThrowBusinessRuleException()
    {
        // Arrange
        var boardId = Guid.NewGuid();
        var userId = Guid.Empty;
        var role = BoardRole.Owner;

        // Act
        var exception = Assert.Throws<BusinessRuleException>(() =>
            BoardMember.Create(boardId, userId, role)
        );

        // Assert
        Assert.Equal("The user id cannot empty.", exception.Message);
        Assert.Equal("Boards.BoardMember.Create.UserId", exception.Code);
    }

    [Fact]
    public void Create_MultipleTimes_ShouldGenerateDifferentIds()
    {
        // Arrange
        var boardId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        // Act
        var firstMember = BoardMember.Create(
            boardId,
            userId,
            BoardRole.Editor
        );

        var secondMember = BoardMember.Create(
            boardId,
            userId,
            BoardRole.Viewer
        );

        // Assert
        Assert.NotEqual(firstMember.Id, secondMember.Id);
    }


    [Fact]
    public void Create_WithInvalidRole_ShouldThrowBusinessRuleException()
    {
        // Arrange
        var boardId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var role = (BoardRole)999;

        // Act
        var exception = Assert.Throws<BusinessRuleException>(() =>
            BoardMember.Create(boardId, userId, role)
        );

        // Assert
        Assert.Equal("The board role is invalid.", exception.Message);
        Assert.Equal("Boards.BoardMember.Create.Role", exception.Code);
    }


}

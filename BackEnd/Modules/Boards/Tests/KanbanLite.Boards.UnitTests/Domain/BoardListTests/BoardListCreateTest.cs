

using KanbanLite.Boards.Domain.Constants.ErrorCodes;
using KanbanLite.Boards.Domain.Entity;
using KanbanLite.SharedKernel.Enums;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Boards.UnitTests.Domain.BoardListTests;

public class BoardListCreateTest
{
    [Theory]
    [InlineData("To Do", "Lista inicial", 0, Color.Red)]
    [InlineData("In Progress", null, 1.5, Color.Blue)]
    [InlineData("Done", "Concluídos", 50, Color.Green)]
    public void Create_ValidData_ShouldCreateBoardListWithDefaultState(
        string title,
        string? description,
        decimal position,
        Color color)
    {
        // Arrange
        var boardId = Guid.NewGuid();

        // Act
        var boardList = BoardList.Create(
            boardId: boardId,
            title: title,
            description: description,
            position: position,
            color: color
        );

        // Assert
        Assert.NotEqual(Guid.Empty, boardList.Id);
        Assert.Equal(boardId, boardList.BoardId);
        Assert.Equal(title.Trim(), boardList.Title);
        Assert.Equal(description?.Trim(), boardList.Description);
        Assert.Equal(position, boardList.Position);
        Assert.Equal(color, boardList.Color);
        Assert.False(boardList.IsFixed);
        Assert.Null(boardList.ArchivedAt);
        Assert.Null(boardList.DeletedAt);
    }

    // BOARD ID VALIDATION

    [Fact]
    public void Create_WithEmptyBoardId_ShouldThrowBusinessRuleException()
    {
        // Arrange
        var boardId = Guid.Empty;

        // Act
        var exception = Assert.Throws<BusinessRuleException>(() =>
            BoardList.Create(
                boardId,
                "To Do",
                "Descrição válida",
                1m,
                Color.Red
            )
        );

        // Assert
        Assert.Equal("The board id is invalid.", exception.Message);
        Assert.Equal(BoardListErrorCodes.Create.BoardId, exception.Code);
    }

    // TITLE VALIDATIONS

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyTitle_ShouldThrowBusinessRuleException(
        string title)
    {
        // Arrange
        var boardId = Guid.NewGuid();

        // Act
        var exception = Assert.Throws<BusinessRuleException>(() =>
            BoardList.Create(
                boardId,
                title,
                "Descrição válida",
                1m,
                Color.Red
            )
        );

        // Assert
        Assert.Equal("The title cannot be null or empty.", exception.Message);
        Assert.Equal(BoardListErrorCodes.Create.Title, exception.Code);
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
            BoardList.Create(
                Guid.NewGuid(),
                title,
                "Descrição válida",
                1m,
                Color.Red
            )
        );

        // Assert
        Assert.Equal(
            "The title must be between 4 and 150 characters long.",
            exception.Message
        );
        Assert.Equal(BoardListErrorCodes.Create.Title, exception.Code);
    }

    // DESCRIPTION VALIDATIONS

    [Theory]
    [InlineData(1001)]
    [InlineData(1500)]
    public void Create_WithTooLongDescription_ShouldThrowBusinessRuleException(
        int length)
    {
        // Arrange
        var description = new string('B', length);

        // Act
        var exception = Assert.Throws<BusinessRuleException>(() =>
            BoardList.Create(
                Guid.NewGuid(),
                "To Do",
                description,
                1m,
                Color.Red
            )
        );

        // Assert
        Assert.Equal(
            "The description must be at most 1000 characters long.",
            exception.Message
        );
        Assert.Equal(BoardListErrorCodes.Create.Description, exception.Code);
    }

    // COLOR ENUM VALIDATION

    [Fact]
    public void Create_WithInvalidColor_ShouldThrowBusinessRuleException()
    {
        // Arrange
        var invalidColor = (Color)999;

        // Act
        var exception = Assert.Throws<BusinessRuleException>(() =>
            BoardList.Create(
                Guid.NewGuid(),
                "To Do",
                "Descrição válida",
                1m,
                invalidColor
            )
        );

        // Assert
        Assert.Equal("The board list color is invalid.", exception.Message);
        Assert.Equal(BoardListErrorCodes.Create.Color, exception.Code);
    }

    // POSITION VALIDATIONS

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-10)]
    [InlineData(50.01)]
    [InlineData(100)]
    public void Create_WithOutOfRangePosition_ShouldThrowBusinessRuleException(
        decimal position)
    {
        // Arrange
        var boardId = Guid.NewGuid();

        // Act
        var exception = Assert.Throws<BusinessRuleException>(() =>
            BoardList.Create(
                boardId,
                "To Do",
                "Descrição válida",
                position,
                Color.Red
            )
        );

        // Assert
        Assert.Equal(
            "The position must be beetwen 0 and 50 number long.",
            exception.Message
        );
        Assert.Equal(BoardListErrorCodes.Create.Position, exception.Code);
    }

    // BOUNDARIES & NORMALIZATION

    [Fact]
    public void Create_WithBoundaryLengthsAndWhitespace_ShouldNormalizeValues()
    {
        // Arrange
        var title = $"  {new string('A', 150)}  ";
        var description = $"  {new string('B', 1000)}  ";

        // Act
        var boardList = BoardList.Create(
            Guid.NewGuid(),
            title,
            description,
            0m,
            Color.Red
        );

        // Assert
        Assert.Equal(150, boardList.Title.Length);
        Assert.Equal(1000, boardList.Description?.Length);
        Assert.Equal(0m, boardList.Position);
    }
}

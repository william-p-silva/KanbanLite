

namespace KanbanLite.Boards.Application.Constants.UseCasesErrorCodes.BoardListError;

public static class CreateBoardListErrorCodes
{
    private const string Prefix = "Boards.BoardList";

    public static class Create
    {
        private const string CreatePrefix = $"{Prefix}.Create";

        public const string BoardId = $"{CreatePrefix}.BoardId";
        public const string UserId = $"{CreatePrefix}.UserId";
        public const string Title = $"{CreatePrefix}.Title";
        public const string Role = $"{CreatePrefix}.Role";

    }
}

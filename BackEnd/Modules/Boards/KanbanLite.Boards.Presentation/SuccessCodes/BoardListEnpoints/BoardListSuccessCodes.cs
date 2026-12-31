

namespace KanbanLite.Boards.Presentation.SuccessCodes.BoardListEnpoints;

public static class BoardListEndpointsSuccessCodes
{
    private const string Prefix = "Boards.BoardList";

    internal static class Post
    {
        private const string PostPrefix = $"{Prefix}.Post";

        public const string List = $"{PostPrefix}.List";
    }

    internal static class Get
    {
        private const string PostPrefix = $"{Prefix}.Get";

        public const string List = $"{PostPrefix}.List";
    }
}

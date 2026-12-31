

namespace KanbanLite.Boards.Presentation.SuccessCodes.BoardEndpoints;

internal static class BoardEndpointsSuccessCodes
{
    private const string Prefix = "Boards.Board";

    internal static class Post
    {
        private const string PostPrefix = $"{Prefix}.Post";

        public const string Board = $"{PostPrefix}.Board";
    }

    internal static class Get
    {
        private const string PostPrefix = $"{Prefix}.Get";

        public const string List = $"{PostPrefix}.List";
    }
}

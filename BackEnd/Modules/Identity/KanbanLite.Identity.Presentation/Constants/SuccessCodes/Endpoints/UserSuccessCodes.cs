
namespace KanbanLite.Identity.Presentation.Constants.SuccessCodes.Endpoints;

internal static class UserSuccessCodes
{
    private const string Prefix = "Identity.User";

    internal static class Post
    {
        private const string PostPrefix = $"{Prefix}.Post";

        public const string Created = $"{PostPrefix}.Created";
        public const string Login = $"{PostPrefix}.Login";
    }

    internal static class Get
    {
        private const string GetPrefix = $"{Prefix}.Get";

        public const string List = $"{GetPrefix}.List";
    }
}
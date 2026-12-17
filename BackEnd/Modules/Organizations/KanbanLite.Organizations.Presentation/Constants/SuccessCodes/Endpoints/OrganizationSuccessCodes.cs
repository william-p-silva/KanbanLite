
namespace KanbanLite.Organizations.Presentation.Constants.SuccessCodes.Endpoints;

internal static class OrganizationSuccessCodes
{
    private const string Prefix = "Organizations.Organization";

    internal static class Post
    {
        private const string PostPrefix = $"{Prefix}.Post";

        public const string Created = $"{PostPrefix}.Created";
    }

    internal static class Get
    {
        private const string GetPrefix = $"{Prefix}.Get";

        public const string List = $"{GetPrefix}.List";
    }
}



namespace KanbanLite.Identity.Domain.Constants.ErrorCodes;

internal static class UserErrorCodes
{
    private const string Prefix = "Identity.User";

    internal static class Create
    {
        private const string CreatePrefix = $"{Prefix}.Create";

        public const string Password = $"{CreatePrefix}.Password";
    }
}

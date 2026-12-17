

namespace KanbanLite.Organizations.Domain.Constants.ErrorCodes;

internal static class OrganizationErrorCodes
{
    private const string Prefix = "Organizations.Organization";

    internal static class Create
    {
        private const string CreatePrefix = $"{Prefix}.Create";

        public const string Title = $"{CreatePrefix}.Title";
        public const string Description = $"{CreatePrefix}.Description";

    }
}


namespace KanbanLite.Organizations.Domain.Constants.ErrorCodes;

internal static class OrganizationMemberErrorCodes
{
    private const string Prefix = "Organizations.OrganizationMember";

    internal static class Create
    {
        private const string CreatePrefix = $"{Prefix}.Create";

        public const string OrganizationId = $"{CreatePrefix}.OrganizationId";
        public const string UserId = $"{CreatePrefix}.UserId";
        public const string Role = $"{CreatePrefix}.Role";
    }
}

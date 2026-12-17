
namespace KanbanLite.Boards.Domain.Constants.ErrorCodes;

internal static class BoardMemberErrorCodes
{
    private const string Prefix = "Boards.BoardMember";

    internal static class Create
    {
        private const string CreatePrefix = $"{Prefix}.Create";

        public const string UserID = $"{CreatePrefix}.UserId";
        public const string BoardId = $"{CreatePrefix}.BoardId";
        public const string Role = $"{CreatePrefix}.BoardId";
    }
}

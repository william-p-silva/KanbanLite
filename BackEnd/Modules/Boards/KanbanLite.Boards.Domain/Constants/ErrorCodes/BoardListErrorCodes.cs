
namespace KanbanLite.Boards.Domain.Constants.ErrorCodes;

internal static class BoardListErrorCodes
{
    private const string Prefix = "Boards.BoardList";

    internal static class Create
    {
        private const string CreatePrefix = $"{Prefix}.Create";

        public const string BoardId = $"{CreatePrefix}.BoardId";
        public const string Title = $"{CreatePrefix}.Title";
        public const string Description = $"{CreatePrefix}.Description";
        public const string Color = $"{CreatePrefix}.Color";
        public const string Position = $"{CreatePrefix}.Position";
    }
}

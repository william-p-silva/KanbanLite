namespace KanbanLite.Boards.Domain.Constants.ErrorCodes;

public static class BoardErrorCodes
{
    private const string Prefix = "Boards.Board";

    public static class Create
    {
        public const string Title = $"{Prefix}.Create.Title";
        public const string Description = $"{Prefix}.Create.Description";
        public const string OrganizationId = $"{Prefix}.Create.OrganizationId";
        public const string CoverColor = $"{Prefix}.Create.CoverColor";
        public const string Visibility = $"{Prefix}.Create.Visibility";
    }
}

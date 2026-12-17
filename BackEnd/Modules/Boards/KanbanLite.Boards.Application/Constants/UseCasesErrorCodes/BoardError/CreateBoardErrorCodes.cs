
namespace KanbanLite.Boards.Application.Constants.UseCasesErrorCodes.BoardError;

internal static class CreateBoardErrorCodes
{
    private const string Prefix = "Boards.Board.Create";

    public const string OrganizationId = $"{Prefix}.OrganizationId";
    public const string UserId = $"{Prefix}.UserId";
    public const string OwnerID = $"{Prefix}.OwnerId";
    public const string Title = $"{Prefix}.Title";

}

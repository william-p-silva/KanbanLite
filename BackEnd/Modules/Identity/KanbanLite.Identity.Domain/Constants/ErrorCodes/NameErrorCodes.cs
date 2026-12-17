
namespace KanbanLite.Identity.Domain.Constants.ErrorCodes;

internal static class NameErrorCodes
{
    private const string Prefix = "Identity.Name";

    internal static class Create
    {
        private const string CreatePrefix = $"{Prefix}.Create";

        public const string Value = $"{CreatePrefix}.Value";
    }
}

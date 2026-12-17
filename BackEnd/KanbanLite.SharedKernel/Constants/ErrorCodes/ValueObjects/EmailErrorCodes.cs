

namespace KanbanLite.SharedKernel.Constants.ErrorCodes.ValueObjects;

public static class EmailErrorCodes
{
    private const string Prefix = "Shared.Email";

    internal static class Create
    {
        private const string CreatePrefix = $"{Prefix}.Create";

        public const string Value = $"{CreatePrefix}.Value";
    }
}

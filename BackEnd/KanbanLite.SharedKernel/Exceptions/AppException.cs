
namespace KanbanLite.SharedKernel.Exceptions;

public class AppException(string message, string code) : Exception(message)
{
    public string Code { get; } = code;
}

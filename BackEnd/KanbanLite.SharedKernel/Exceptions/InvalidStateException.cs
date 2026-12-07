
namespace KanbanLite.SharedKernel.Exceptions;

public class InvalidStateException(string message, string code = "invalid_state")
    : AppException(message, code);

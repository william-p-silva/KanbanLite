
namespace KanbanLite.SharedKernel.Exceptions;

public class NotFoundException(string message, string code = "not_found")
    : AppException(message, code);

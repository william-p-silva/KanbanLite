
namespace KanbanLite.SharedKernel.Exceptions;

public class BusinessRuleException(string message, string code = "business_rule")
    : AppException(message, code);
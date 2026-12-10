
namespace KanbanLite.SharedKernel.DTOs.API;

public sealed record ErrorResponse
{
    public bool Success { get; init; } = false;
    public string Title { get; init; } = string.Empty;
    public string Code { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string Instance { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    private ErrorResponse(
        string title,
        string code,
        string message,
        string instance)
    {
        Title = title;
        Code = code;
        Message = message;
        Instance = instance;
    }

    public static ErrorResponse Create(
        string title,
        string code,
        string message,
        string instance
        )
    {
        return new ErrorResponse(title, code, message, instance);
    }
}

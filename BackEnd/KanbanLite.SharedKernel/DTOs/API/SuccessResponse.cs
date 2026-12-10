namespace KanbanLite.SharedKernel.DTOs.API;

public sealed record SuccessResponse<T>
{
    public bool Success { get; init; } = true;
    public string Code { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    private SuccessResponse(
        string code,
        string message,
        T? data)
    {
        Code = code;
        Message = message;
        Data = data;
    }

    public static SuccessResponse<T> Create(
        string message,
        T? data,
        string code = "")
    {
        return new SuccessResponse<T>(code, message, data);
    }
}
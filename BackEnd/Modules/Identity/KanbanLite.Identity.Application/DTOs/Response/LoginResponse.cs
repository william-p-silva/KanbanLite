

namespace KanbanLite.Identity.Application.DTOs.Response;

public sealed record LoginResponse
{
    public required string Token { get; init; }
    public required UserResponse User { get; init; }
}

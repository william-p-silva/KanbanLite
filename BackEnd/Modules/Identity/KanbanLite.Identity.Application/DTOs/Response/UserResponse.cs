

namespace KanbanLite.Identity.Application.DTOs.Response;

public sealed record UserResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string AvatarUrl { get; init; } = string.Empty;
    public DateTime? UpdatedAt { get; init; }
    public DateTime? DeletedAt { get; init; }
    public DateTime CreatedAt { get; init; }
}

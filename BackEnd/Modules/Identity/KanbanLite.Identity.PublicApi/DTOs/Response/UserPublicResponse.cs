

using KanbanLite.Identity.PublicApi.Enums;

namespace KanbanLite.Identity.PublicApi.DTOs.Response;

public sealed record UserPublicResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public UserPublicRole Role { get; init; }
    public StatusPublic Status { get; init; }
    public string AvatarUrl { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}

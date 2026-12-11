namespace KanbanLite.Identity.Application.DTOs.Request;

public sealed record LoginRequest
{
    public required string Password { get; init; }
    public required string Email { get; init; }
}
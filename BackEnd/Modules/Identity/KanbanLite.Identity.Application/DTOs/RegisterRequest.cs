

using KanbanLite.Identity.Domain.Enums;

namespace KanbanLite.Identity.Application.DTOs;

public sealed record RegisterRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public SystemRole Role { get; set; }
}

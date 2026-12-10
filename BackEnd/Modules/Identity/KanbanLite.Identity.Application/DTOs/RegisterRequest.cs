

using KanbanLite.Identity.Domain.Enums;

namespace KanbanLite.Identity.Application.DTOs;

public sealed record RegisterRequest
{
    public required string Name { get; set; } 
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required SystemRole Role { get; set; }
}

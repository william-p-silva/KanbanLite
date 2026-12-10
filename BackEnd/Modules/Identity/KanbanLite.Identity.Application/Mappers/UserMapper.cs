

using KanbanLite.Identity.Application.DTOs.Response;
using KanbanLite.Identity.Domain.Entity;

namespace KanbanLite.Identity.Application.Mappers;

public static class UserMapper
{
    public static UserResponse ToResponse(this User user)
    {
        return new UserResponse()
        {
            Id = user.Id,
            Email = user.Email.Value,
            Name = user.Name.ToString(),
            Role = user.SystemRole.ToString(),
            Status = user.Status.ToString(),
            AvatarUrl = user.AvatarUrl,
            CreatedAt = user.CreatedAt,
            DeletedAt = user.DeletedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}

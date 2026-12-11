

using KanbanLite.Identity.Domain.Entity;
using KanbanLite.Identity.Domain.Enums;
using KanbanLite.Identity.PublicApi.DTOs.Response;
using KanbanLite.Identity.PublicApi.Enums;


namespace KanbanLite.Identity.Application.PublicServices.Mappers;

public static class UserPublicMapper
{
    public static UserPublicResponse ToPublicResponse(this User user)
    {
        return new UserPublicResponse
        {
            Id = user.Id,
            Email = user.Email.Value,
            Name = user.Name.ToString(),
            Role = EnumMapper.ParseEnumToEnum<UserPublicRole, SystemRole>(user.SystemRole),
            Status = EnumMapper.ParseEnumToEnum<StatusPublic, Status>(user.Status),
            AvatarUrl = user.AvatarUrl,
            CreatedAt = user.CreatedAt            
        };
    }
}

//- UserPublicResponse: informações gerais.
//- UserSummaryResponse: informações mínimas para listagens.
//- UserDetailsResponse: informações adicionais.

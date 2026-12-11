using KanbanLite.Identity.Application.Interfaces.Repository;
using KanbanLite.Identity.Application.PublicServices.Mappers;
using KanbanLite.Identity.Domain.Enums;
using KanbanLite.Identity.PublicApi.Contracts;
using KanbanLite.Identity.PublicApi.DTOs.Response;
using KanbanLite.Identity.PublicApi.Enums;

namespace KanbanLite.Identity.Application.PublicServices.Contracts;

public sealed class UserPublicApi(
    IUserRepository userRepository
    ) : IUserPublicApi
{
    public async Task<UserPublicResponse?> FindUserById(
        Guid id, 
        StatusPublic? status = null, 
        CancellationToken cancellation = default)
    {
        var domainStatus = ConvertStatus(status);

        var user = await userRepository.FindByIdAsync(id, domainStatus, cancellation);

        return user?.ToPublicResponse();
    }




    private static Status? ConvertStatus(StatusPublic? status)
    {
        return status.HasValue
            ? EnumMapper.ParseEnumToEnum<Status, StatusPublic>(status.Value)
            : null;
    }
}

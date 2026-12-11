
using KanbanLite.Identity.PublicApi.DTOs.Response;
using KanbanLite.Identity.PublicApi.Enums;

namespace KanbanLite.Identity.PublicApi.Contracts;

public interface IUserPublicApi
{
    Task<UserPublicResponse?> FindUserById(
        Guid id, 
        StatusPublic? status = null, 
        CancellationToken cancellation = default);


}

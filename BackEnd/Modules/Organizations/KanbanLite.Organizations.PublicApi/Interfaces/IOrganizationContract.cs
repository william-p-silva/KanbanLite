

using KanbanLite.Organizations.PublicApi.DTOs.Organization.Responses;
using KanbanLite.Organizations.PublicApi.Enums.Organization;

namespace KanbanLite.Organizations.PublicApi.Interfaces;

public interface IOrganizationContract
{
    Task<OrganizationPublicResponse?> FindById(
        Guid id,
        bool incluedMembers = false,
        OrganizationStatusPublic? status = null,
        CancellationToken cancellation = default
        );

    Task<OrganizationPublicResponse?> FindByIdAndUserId(
        Guid id,
        Guid userId,
        bool incluedMembers = false,
        OrganizationStatusPublic? status = null,
        CancellationToken cancellation = default
        );

    Task<List<OrganizationPublicResponse>> GetList(
        bool incluedMembers = false,
        OrganizationStatusPublic? status = null,
        CancellationToken cancellation = default
        );
}

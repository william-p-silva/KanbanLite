
using KanbanLite.Organizations.Domain.Entity;
using KanbanLite.Organizations.Domain.Enums;

namespace KanbanLite.Organizations.Application.Interfaces.Repositorys;

public interface IOrganizationRepository
{
    Task AddAsync(Organization organization, CancellationToken cancellation = default);

    Task<Organization?> FindByTitle(
        string title,
        OrganizationStatus? organizationStatus = null,
        CancellationToken cancellation = default);

    Task<Organization?> FindById(
        Guid id,
        bool IncludeMembers = false,
        OrganizationStatus? organizationStatus = null,
        CancellationToken cancellation = default);

    Task<List<Organization>> GetList(
        OrganizationStatus? organizationStatus = null,
        CancellationToken cancellation = default);

    Task<List<Organization>> GetListByUserId(
        Guid userId,
        OrganizationStatus? organizationStatus = null,
        bool includeOwner = false,
        CancellationToken cancellation = default);
}

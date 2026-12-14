

using KanbanLite.Organizations.Application.Interfaces.Repositorys;
using KanbanLite.Organizations.Domain.Entity;
using KanbanLite.Organizations.Domain.Enums;
using KanbanLite.Organizations.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace KanbanLite.Organizations.Infrastructure.Data.Repository;

public class OrganizationRepository(OrganizationsDbContext context) : IOrganizationRepository
{
    public async Task AddAsync(
        Organization organization, 
        CancellationToken cancellation = default)
    {
        await context.Organizations.AddAsync(organization, cancellation);
    }

    public Task<Organization?> FindById(
        Guid id,
        bool IncludeMembers = false,
        OrganizationStatus? organizationStatus = null, 
        CancellationToken cancellation = default)
    {
        var query = context.Organizations.AsQueryable();

        if (organizationStatus != null)
            query = query.Where(x => x.Status == organizationStatus);

        if (IncludeMembers)
            query = query.Include(x => x.Members);
        else if (!IncludeMembers)
            query = query.Include(x => 
                x.Members.FirstOrDefault(x => x.Role == OrganizationRole.Owner));

        return query.FirstOrDefaultAsync(x => x.Id == id, cancellation);
    }

    public Task<Organization?> FindByTitle(
        string title, 
        OrganizationStatus? organizationStatus = null, 
        CancellationToken cancellation = default)
    {
        var query = context.Organizations.AsQueryable();

        if (organizationStatus != null)
            query = query.Where(x => x.Status == organizationStatus);

        return query.FirstOrDefaultAsync(x => 
                x.Title.ToLower() == title.ToLower(), cancellation); 
    }

    public Task<List<Organization>> GetList(
        OrganizationStatus? organizationStatus = null, 
        CancellationToken cancellation = default)
    {
        var query = context.Organizations.AsQueryable();

        if (organizationStatus != null)
            query = query.Where(x => x.Status == organizationStatus);

        return query.ToListAsync(cancellation);
    }

    public Task<List<Organization>> GetListByUserId(
        Guid userId, 
        OrganizationStatus? organizationStatus = null,
        bool includeOwner = false,
        CancellationToken cancellation = default)
    {
        var query = context.Organizations
            .AsQueryable();

        if (organizationStatus != null)
            query = query.Where(x => x.Status == organizationStatus);

        if (includeOwner)
            query = query.Include(x => x.Members);

        return query
            .Where(x => x.Members.Any(m => m.UserId == userId))
            .ToListAsync(cancellation);
    }
}

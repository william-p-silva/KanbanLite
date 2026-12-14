
using KanbanLite.Identity.PublicApi.Enums;
using KanbanLite.Organizations.Application.Interfaces.Repositorys;
using KanbanLite.Organizations.Application.Mappers.OrganizationMappers.Public;
using KanbanLite.Organizations.Domain.Enums;
using KanbanLite.Organizations.PublicApi.DTOs.Organization.Responses;
using KanbanLite.Organizations.PublicApi.Enums.Organization;
using KanbanLite.Organizations.PublicApi.Interfaces;
using KanbanLite.SharedKernel.Mappers;
using System.Net.NetworkInformation;

namespace KanbanLite.Organizations.Application.Contracts;

public sealed class OrganizationContract(
    IOrganizationRepository organizationRepository
    ) : IOrganizationContract
{
    public async Task<OrganizationPublicResponse?> FindById(
        Guid id, 
        bool incluedMembers = false, 
        OrganizationStatusPublic? status = null, 
        CancellationToken cancellation = default)
    {
        var statusConvert = ConvertStatus(status);

        var org = await organizationRepository.FindById(
            id, 
            false, 
            statusConvert, 
            cancellation);

        return org?.ToPublicResponse();
    }

    public Task<OrganizationPublicResponse?> FindByIdAndUserId(Guid id, Guid userId, bool incluedMembers = false, OrganizationStatusPublic? status = null, CancellationToken cancellation = default)
    {
        throw new NotImplementedException();
    }

    public Task<List<OrganizationPublicResponse>> GetList(bool incluedMembers = false, OrganizationStatusPublic? status = null, CancellationToken cancellation = default)
    {
        throw new NotImplementedException();
    }



    private static OrganizationStatus? ConvertStatus(OrganizationStatusPublic? status)
    {
        return status.HasValue
            ? EnumMapper.ParseEnumToEnum<OrganizationStatus, OrganizationStatusPublic>(status.Value)
            : null;
    }
}

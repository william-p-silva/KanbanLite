

using KanbanLite.Organizations.Application.DTOs.Organization.Responses;
using KanbanLite.Organizations.Application.Interfaces.Repositorys;
using KanbanLite.Organizations.Application.Mappers.OrganizationMappers;
using KanbanLite.Organizations.Domain.Enums;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Organizations.Application.UseCases.OrganizationUseCases;

public sealed class ListOrganizationUseCase(
    IOrganizationRepository organizationRepository
    )
{
    public async Task<List<OrganizationResponse>> ExecuteAsync(
        Guid userId,
        CancellationToken cancellationToken,
        bool owner = false,
        OrganizationStatus? status = null
        )
    {
        if (userId == Guid.Empty)
            throw new InvalidStateException("Id of user cannot be null or empty");

        var orogs = await organizationRepository.GetListByUserId(
                    userId,
                    status,
                    owner,
                    cancellationToken);

        return orogs.Select(x => x.ToResponse()).ToList();
    }
}

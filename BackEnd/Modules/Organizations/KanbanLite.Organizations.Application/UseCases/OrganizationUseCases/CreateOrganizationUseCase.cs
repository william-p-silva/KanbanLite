

using KanbanLite.Identity.PublicApi.Contracts;
using KanbanLite.Identity.PublicApi.Enums;
using KanbanLite.Organizations.Application.Constants.UseCaseErrorCodes.Organization;
using KanbanLite.Organizations.Application.DTOs.Organization.Requests;
using KanbanLite.Organizations.Application.DTOs.Organization.Responses;
using KanbanLite.Organizations.Application.Interfaces.Repositorys;
using KanbanLite.Organizations.Application.Mappers.OrganizationMappers;
using KanbanLite.Organizations.Domain.Entity;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Organizations.Application.UseCases.OrganizationUseCases;

public sealed class CreateOrganizationUseCase(
    IOrganizationRepository organizationRepository,
    IUserPublicApi userPublicApi,
    IUnitOfWork unitOfWork
    )
{
    public async Task<OrganizationResponse> ExecuteAsync(
        Guid userId, 
        CreateOrganizationRequest request,
        CancellationToken cancellation
        )
    {
        var user = await userPublicApi.FindUserById(
            userId, StatusPublic.Active, cancellation)
                ?? throw new NotFoundException("User do not found or status not valid",
                    code: CreateOrganizationErrorCodes.UserId
                );

        var orgExist = await organizationRepository.FindByTitle(
            request.Title, null, cancellation);

        if (orgExist != null)
            throw new BusinessRuleException(
                "There is already an organization with this title.", 
                    code: CreateOrganizationErrorCodes.Title
                );

        var organization = Organization.Create(
            request.Title,
            request.Description,
            user.Id
            );

        await organizationRepository.AddAsync(organization, cancellation);

        await unitOfWork.CommitAsync(cancellation);

        return organization.ToResponse();
    }
}



using KanbanLite.Organizations.Application.DTOs.Organization.Requests;
using KanbanLite.Organizations.Application.DTOs.Organization.Responses;
using KanbanLite.Organizations.Application.UseCases.OrganizationUseCases;
using KanbanLite.SharedKernel.Abstractions.Security;
using KanbanLite.SharedKernel.DTOs.API;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace KanbanLite.Organizations.Presentation.Endpoints;

public static class OrganizationEndpoints
{
    public static IEndpointRouteBuilder MapOrganizationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/organization")
            .WithTags("Organizations")
            .RequireAuthorization();

        group.MapPost("/create", async (
            [FromBody] CreateOrganizationRequest request,
            [FromServices] CreateOrganizationUseCase createOrganizationUseCase,
            [FromServices] ICurrentUser currentUser,
            CancellationToken cancellation
            ) =>
        {
            var userId = currentUser.UserId;

            if (userId is null)
                return Results.Unauthorized();

            var response = await createOrganizationUseCase.ExecuteAsync(
                userId.Value, 
                request, 
                cancellation);

            return Results.Created(
                "/organization/create",
                SuccessResponse<OrganizationResponse>.Create(
                    "Organization successfully created.",
                    response,
                    code: "Organizations.Organization.Created")
                );
        });

        return app;
    }
}

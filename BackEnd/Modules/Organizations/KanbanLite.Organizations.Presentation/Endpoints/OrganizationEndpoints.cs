

using KanbanLite.Organizations.Application.DTOs.Organization.Requests;
using KanbanLite.Organizations.Application.DTOs.Organization.Responses;
using KanbanLite.Organizations.Application.UseCases.OrganizationUseCases;
using KanbanLite.Organizations.Domain.Enums;
using KanbanLite.Organizations.Presentation.Constants.SuccessCodes.Endpoints;
using KanbanLite.SharedKernel.Abstractions.Security;
using KanbanLite.SharedKernel.DTOs.API;
using KanbanLite.SharedKernel.Exceptions;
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
                    code: OrganizationSuccessCodes.Post.Created
                    )
                );
        })
        .Produces<SuccessResponse<OrganizationResponse>>(StatusCodes.Status201Created)    
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapGet("/list/{owner:bool}/{status?}", async (
            [FromServices] ListOrganizationUseCase listOrganizationUseCase,
            CancellationToken cancellation,
            [FromServices] ICurrentUser currentUser,
            [FromRoute] bool owner = true,
            [FromRoute] string? status = null
            ) =>
        {
            var userId = currentUser.UserId;

            if (userId is null)
                return Results.Unauthorized();

            OrganizationStatus? parsedStatus = null;

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (!Enum.TryParse<OrganizationStatus>(status, ignoreCase: true, out var enumValue) ||
                    !Enum.IsDefined(enumValue))
                {
                    throw new InvalidStateException(
                        $"Invalid organization status '{status}'.",
                        code: "Organizations.Organization.List.InvalidStatus");
                }

                parsedStatus = enumValue;
            }

            var response = await listOrganizationUseCase.ExecuteAsync(
                userId.Value,
                cancellation,
                owner,
                parsedStatus);

            return Results.Ok(SuccessResponse<List<OrganizationResponse>>.Create(
                "List of Organizations",
                response,
                code: OrganizationSuccessCodes.Get.List
                )
            );
        })
        .Produces<SuccessResponse<List<OrganizationResponse>>>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        return app;
    }
}

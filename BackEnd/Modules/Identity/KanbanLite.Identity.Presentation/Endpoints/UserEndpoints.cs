

using KanbanLite.Identity.Application.DTOs;
using KanbanLite.Identity.Application.DTOs.Response;
using KanbanLite.Identity.Application.UseCases;
using KanbanLite.SharedKernel.DTOs.API;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace KanbanLite.Identity.Presentation.Endpoints;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(
        this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("users").WithTags("Users");

        g.MapPost("/register", async (
            [FromBody] RegisterRequest request,
            [FromServices] RegisterUseCase registerUseCase,
            CancellationToken cancellation) =>
        {
            var response = await registerUseCase.ExecuteAsync(
                request, cancellation);

            return Results.Created(
                "/users/register",
                SuccessResponse<UserResponse>.Create(
                    "User successfully registered.",
                    response,
                    "Identity.User.Post"
                ));
        })
        .Produces<SuccessResponse<UserResponse>>(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        return app;
    }
}



using KanbanLite.Identity.Application.DTOs;
using KanbanLite.Identity.Application.DTOs.Request;
using KanbanLite.Identity.Application.DTOs.Response;
using KanbanLite.Identity.Application.UseCases;
using KanbanLite.Identity.Application.UseCases.Auth;
using KanbanLite.Identity.Presentation.Constants.SuccessCodes.Endpoints;
using KanbanLite.SharedKernel.DTOs.API;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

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
                   code: UserSuccessCodes.Post.Created
                ));
        })
        .AllowAnonymous()
        .Produces<SuccessResponse<UserResponse>>(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);


        g.MapPost("/login", async (
            [FromBody] LoginRequest request,
            [FromServices] LoginUseCase loginUseCase,
            HttpContext context,
            CancellationToken cancellation
            ) =>
        {
            var response = await loginUseCase.ExecuteAsync(request, cancellation);

            context.Response.Cookies.Append("token", response.Token,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddHours(4),
                    IsEssential = true,
                    Path = "/"
                });

            return Results.Ok(SuccessResponse<UserResponse>.Create(
                "Successfully authenticated.", 
                response.User,
                code: UserSuccessCodes.Post.Login
                ));
        })
        .AllowAnonymous()
        .Produces<SuccessResponse<UserResponse>>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        

        return app;
    }
}

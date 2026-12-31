
using KanbanLite.Boards.Application.DTOs.Board.Requests;
using KanbanLite.Boards.Application.DTOs.Board.Responses;
using KanbanLite.Boards.Application.UseCases.BoardUseCases;
using KanbanLite.Boards.Application.UseCases.BoardUseCases.Gets;
using KanbanLite.Boards.Domain.Enums;
using KanbanLite.Boards.Presentation.SuccessCodes.BoardEndpoints;
using KanbanLite.SharedKernel.Abstractions.Security;
using KanbanLite.SharedKernel.DTOs.API;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace KanbanLite.Boards.Presentation.Endpoints.BoardEndpoints;

public static class BoardEndpoints
{
    public static IEndpointRouteBuilder MapBoardEndpoint(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/board")
                    .RequireAuthorization()
                    .WithTags("Boards");

        g.MapPost(
            "/create",
            async (
                [FromBody] CreateBoardRequest request,
                [FromServices] CreateBoardUseCase createBoardUseCase,
                [FromServices] ICurrentUser currentUser,
                CancellationToken cancellation
                ) =>
            {
                var userId = currentUser.UserId;

                if (userId is null)
                    return Results.Unauthorized();

                var response = await createBoardUseCase.ExecuteAsync(
                    userId.Value,
                    request,
                    cancellation
                    );

                return Results.Created(
                    "kanban-lite/board/create",
                    SuccessResponse<BoardResponse>.Create(
                        "Board successfully create",
                        response,
                        code: BoardEndpointsSuccessCodes.Post.Board
                        )
                    );
            })
            .Produces<SuccessResponse<BoardResponse>>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        g.MapGet(
            "/list",
            async (
                [FromServices] ListBoardsUseCase listBoardsUseCase,
                [FromServices] ICurrentUser currentUser,
                CancellationToken cancellation,
                [FromQuery] bool includeLists = false,
                [FromQuery] bool includeMembers = false,
                [FromQuery] BoardStatus? boardStatus = null
               ) =>
            {
                    var userId = currentUser.UserId;

                    if (userId is null)
                        return Results.Unauthorized();

                    var response = await listBoardsUseCase.ExecuteAsync(
                            userId.Value,
                            includeLists,
                            includeMembers,
                            boardStatus,
                            cancellation
                        );

                    return Results.Ok(
                        SuccessResponse<IReadOnlyList<BoardResponse>>.Create(
                            "List of boards containing the logged-in user's ID.",
                            response,
                            code: BoardEndpointsSuccessCodes.Get.List
                            )
                        );
                }
            )
            .Produces<SuccessResponse<IReadOnlyList<BoardResponse>>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);


        return app;
    }
}

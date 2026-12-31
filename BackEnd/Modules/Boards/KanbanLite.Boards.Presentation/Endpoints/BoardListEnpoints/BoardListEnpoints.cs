

using KanbanLite.Boards.Application.DTOs.BoardList.Requests;
using KanbanLite.Boards.Application.DTOs.BoardList.Responses;
using KanbanLite.Boards.Application.UseCases.BoardListUseCases;
using KanbanLite.Boards.Application.UseCases.BoardListUseCases.Gets;
using KanbanLite.Boards.Presentation.SuccessCodes.BoardListEnpoints;
using KanbanLite.SharedKernel.Abstractions.Security;
using KanbanLite.SharedKernel.DTOs.API;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace KanbanLite.Boards.Presentation.Endpoints.BoardListEnpoints;

public static class BoardListEnpoints
{
    public static IEndpointRouteBuilder MapBoardListEnpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/board-list")
            .RequireAuthorization()
            .WithTags("BoardsLists");

        g.MapPost("create", async (
            [FromServices] CreateBoardListUseCase createBoardListUseCase,
            [FromBody] CreateBoardListRequest request,
            [FromServices] ICurrentUser currentUser,
            CancellationToken cancellation
            ) =>
        {
            var userId = currentUser.UserId;

            if (userId is null)
                return Results.Unauthorized();

            var response = await createBoardListUseCase.ExecuteAsync(userId.Value, request, cancellation);

            return Results.Created(
                "board-list/create",
                SuccessResponse<BoardListResponse>.Create(
                    "The list created in board",
                    response,
                    code: BoardListEndpointsSuccessCodes.Post.List
                    )
                );
        })
        .Produces<SuccessResponse<BoardListResponse>>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        g.MapGet(
            "/list",
            async (
                [FromServices] ListBoardListsUseCase listBoardListsUseCase,
                [FromQuery] Guid boardId,
                [FromServices] ICurrentUser currentUser,
                CancellationToken cancellation,
                [FromQuery] bool includeArchived = false,
                [FromQuery] bool includeDeleted = false
                ) =>
            {
                var userId = currentUser.UserId;

                if (userId is null)
                    return Results.Unauthorized();

                var response = await listBoardListsUseCase.ExecuteAsync(
                    boardId,
                    userId.Value,
                    cancellation,
                    includeArchived,
                    includeDeleted
                    );

                return Results.Ok(
                    SuccessResponse<IReadOnlyList<BoardListResponse>>.Create(
                        "List of lists with board.",
                        response,
                        code: BoardListEndpointsSuccessCodes.Get.List
                        )
                    );
            }
            )
            .Produces<SuccessResponse<IReadOnlyList<BoardListResponse>>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);
        

        return app;
    }
}

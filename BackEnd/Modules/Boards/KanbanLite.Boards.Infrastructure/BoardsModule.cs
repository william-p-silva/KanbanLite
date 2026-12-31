using KanbanLite.Boards.Application.Interfaces.Repositorys;
using KanbanLite.Boards.Application.UseCases.BoardListUseCases;
using KanbanLite.Boards.Application.UseCases.BoardListUseCases.Gets;
using KanbanLite.Boards.Application.UseCases.BoardUseCases;
using KanbanLite.Boards.Application.UseCases.BoardUseCases.Gets;
using KanbanLite.Boards.Infrastructure.Data.Context;
using KanbanLite.Boards.Infrastructure.Data.Repositorys;
using KanbanLite.SharedKernel.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace KanbanLite.Boards.Infrastructure;

public static class BoardsModule
{
    public static IServiceCollection AddBoardsModule(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("KanbanLite")
           ?? throw new InvalidStateException(
               "Connection string 'KanbanLite' não encontrada.");

        services.AddDbContext<BoardsDbContext>(op =>
            op.UseSqlServer(
                connectionString,
                sqlOptions =>
                    sqlOptions.MigrationsHistoryTable(
                        "__EFMigrationsHistory",
                        "Boards"))
            );

        //Repositorys
        services.AddScoped<IBoardRepository, BoardRepository>();
        services.AddScoped<IBoardListRepository, BoardListRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        //UseCase
        services.AddScoped<CreateBoardUseCase>();
        services.AddScoped<CreateBoardListUseCase>();
        services.AddScoped<ListBoardsUseCase>();
        services.AddScoped<ListBoardListsUseCase>();

        return services;
    }
}



//dotnet ef migrations add InitialCreate `
//  --project Modules\Boards\KanbanLite.Boards.Infrastructure `
//  --startup-project KanbanLite.Host `
//  --context BoardsDbContext `
//  --output-dir Migrations

//dotnet ef database update `
//  --project Modules\Boards\KanbanLite.Boards.Infrastructure `
//  --startup-project KanbanLite.Host `
//  --context BoardsDbContext
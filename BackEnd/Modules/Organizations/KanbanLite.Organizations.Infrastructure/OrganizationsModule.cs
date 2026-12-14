using KanbanLite.Organizations.Application.Contracts;
using KanbanLite.Organizations.Application.Interfaces.Repositorys;
using KanbanLite.Organizations.Application.UseCases.OrganizationUseCases;
using KanbanLite.Organizations.Infrastructure.Data.Context;
using KanbanLite.Organizations.Infrastructure.Data.Repository;
using KanbanLite.Organizations.PublicApi.Interfaces;
using KanbanLite.SharedKernel.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KanbanLite.Organizations.Infrastructure;

public static class OrganizationsModule
{
    public static IServiceCollection AddOrganizationsModule(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("KanbanLite")
           ?? throw new InvalidStateException(
               "Connection string 'KanbanLite' não encontrada.");

        services.AddDbContext<OrganizationsDbContext>(op =>
            op.UseSqlServer(
                connectionString,
                sqlOptions =>
                    sqlOptions.MigrationsHistoryTable(
                        "__EFMigrationsHistory",
                        "Organizations"))
            );

        //Contracts
        services.AddScoped<IOrganizationContract, OrganizationContract>();

        //Repositorys
        services.AddScoped<IOrganizationRepository, OrganizationRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        //Use Cases
        services.AddScoped<CreateOrganizationUseCase>();
        services.AddScoped<ListOrganizationUseCase>();

        return services;
    }
}

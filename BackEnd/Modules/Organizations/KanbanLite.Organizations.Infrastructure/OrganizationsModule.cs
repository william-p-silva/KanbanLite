using KanbanLite.Organizations.Infrastructure.Data.Context;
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
           ?? throw new InvalidOperationException(
               "Connection string 'KanbanLite' não encontrada.");

        services.AddDbContext<OrganizationsDbContext>(op =>
            op.UseSqlServer(
                connectionString,
                sqlOptions =>
                    sqlOptions.MigrationsHistoryTable(
                        "__EFMigrationsHistory",
                        "Organizations"))
            );

        return services;
    }
}

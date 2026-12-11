using KanbanLite.Identity.Application.Interfaces.Repository;
using KanbanLite.Identity.Application.Interfaces.Security;
using KanbanLite.Identity.Application.PublicServices.Contracts;
using KanbanLite.Identity.Application.UseCases;
using KanbanLite.Identity.Application.UseCases.Auth;
using KanbanLite.Identity.Infrastructure.Data.Context;
using KanbanLite.Identity.Infrastructure.Data.Repositorys;
using KanbanLite.Identity.Infrastructure.Security;
using KanbanLite.Identity.Infrastructure.Settings;
using KanbanLite.Identity.PublicApi.Contracts;
using KanbanLite.SharedKernel.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KanbanLite.Identity.Infrastructure;

public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("KanbanLite")
           ?? throw new InvalidStateException(
               "Connection string 'KanbanLite' não encontrada.");

        services.AddDbContext<IdentityDbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sqlOptions =>
                    sqlOptions.MigrationsHistoryTable(
                        "__EFMigrationsHistory",
                        "Identity")));

        //Settings
        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));

        //Security
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenService, TokenService>();
        
        //Repositorys
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        //UseCases
        services.AddScoped<RegisterUseCase>();
        services.AddScoped<LoginUseCase>();


        //Contracts
        services.AddScoped<IUserPublicApi, UserPublicApi>();


        return services;
    }
}

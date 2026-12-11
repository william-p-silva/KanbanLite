using KanbanLite.Host.Configurations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace KanbanLite.Host.Dependencies;

public static class AuthenticationDependency
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration
            .GetSection("Jwt")
            .Get<JwtSettings>()
                ?? throw new InvalidOperationException(
                    "JWT configuration not found.");

        var key = Encoding.UTF8.GetBytes(jwt.Key);

        if (key.Length < 32)
            throw new InvalidOperationException(
                "JWT key must contain at least 32 bytes.");

        services.AddAuthentication(
            JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = jwt.Issuer,
                        ValidAudience = jwt.Audience,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(key),

                        ClockSkew = TimeSpan.FromSeconds(30)
                    };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request
                            .Cookies["token"];

                        return Task.CompletedTask;
                    }
                };
            });


        services.AddAuthorization();

        return services;
    }
}

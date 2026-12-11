
using Microsoft.OpenApi;

namespace KanbanLite.Host.Dependencies;

public static class OpenApiDependency
{
    public static IServiceCollection AddOpenApiDocumentation(
        this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                document.Components ??= new OpenApiComponents();

                document.Components.SecuritySchemes ??=
                    new Dictionary<string, IOpenApiSecurityScheme>();

                document.Components.SecuritySchemes.Add(
                    "CookieAuth",
                    new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.ApiKey,
                        In = ParameterLocation.Cookie,
                        Name = "token",
                        Description = "JWT authentication using HttpOnly cookie."
                    });

                return Task.CompletedTask;
            });

            options.AddOperationTransformer((operation, context, cancellationToken) =>
            {
                var requiresAuthorization = context.Description
                    .ActionDescriptor.EndpointMetadata
                    .Any(metadata => metadata is Microsoft.AspNetCore.Authorization.IAuthorizeData);

                var allowsAnonymous = context.Description
                    .ActionDescriptor.EndpointMetadata
                    .Any(metadata => metadata is Microsoft.AspNetCore.Authorization.IAllowAnonymous);

                if (requiresAuthorization && !allowsAnonymous)
                {
                    operation.Security =
                    [
                        new OpenApiSecurityRequirement
                        {
                            [new OpenApiSecuritySchemeReference(
                                "CookieAuth",
                                context.Document)] = []
                        }
                    ];
                }

                return Task.CompletedTask;
            });
        });

        return services;
    }
}

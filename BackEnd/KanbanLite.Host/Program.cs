using KanbanLite.Host.Dependencies;
using KanbanLite.Host.Middlewares;
using KanbanLite.Identity.Domain.Enums;
using KanbanLite.Identity.Presentation.Endpoints;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApiDocumentation();

builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddModules(builder.Configuration);

builder.Services.AddCurrentUser();

builder.Services.AddExceptionHandler<ExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("KanbanLite API")
            .WithClassicLayout()
            .WithTheme(ScalarTheme.Alternate)
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

var api = app.MapGroup("kanban-lite");

api.AddEndpoints();

app.Run();


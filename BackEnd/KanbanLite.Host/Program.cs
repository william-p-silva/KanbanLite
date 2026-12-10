using KanbanLite.Host.Dependencies;
using KanbanLite.Identity.Domain.Enums;
using KanbanLite.Identity.Presentation.Endpoints;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddModules(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

var api = app.MapGroup("kanbanlite");

api.AddEndpoints();

app.Run();

//Rodar migration em todos os modulos

//$startup = "KanbanLite.Host"
//$modules = "Identity", "Organizations", "Boards", "Cards", "Notifications"

//foreach ($m in $modules) {
//    $proj = "Modules\$m\KanbanLite.$m.Infrastructure"

//    dotnet ef migrations add InitialCreate `
//        --project $proj `
//        --startup-project $startup `
//        --context "${m}DbContext" `
//        --output-dir Migrations

//    dotnet ef database update `
//        --project $proj `
//        --startup-project $startup `
//        --context "${m}DbContext"
//}

//Rodar migration em um modulo

//$proj = "Modules\Organizations\KanbanLite.Organizations.Infrastructure"
//dotnet ef migrations add InitialCreate `
//  --project $proj --startup-project KanbanLite.Host `
//  --context OrganizationsDbContext --output-dir Migrations
//dotnet ef database update `
//  --project $proj --startup-project KanbanLite.Host `
//  --context OrganizationsDbContext
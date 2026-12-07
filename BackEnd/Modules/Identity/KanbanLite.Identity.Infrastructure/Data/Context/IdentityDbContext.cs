
using KanbanLite.Identity.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace KanbanLite.Identity.Infrastructure.Data.Context;


internal class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("Identity");

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(IdentityDbContext).Assembly
        );
    }
}

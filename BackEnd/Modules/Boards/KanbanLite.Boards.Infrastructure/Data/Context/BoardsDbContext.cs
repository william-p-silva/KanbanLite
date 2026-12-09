
using KanbanLite.Boards.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace KanbanLite.Boards.Infrastructure.Data.Context;

internal class BoardsDbContext(DbContextOptions<BoardsDbContext> options) : DbContext(options)
{
    public DbSet<Board> Boards => Set<Board>();
    public DbSet<BoardInvitation> BoardInvitations => Set<BoardInvitation>();
    public DbSet<BoardMember> BoardMembers => Set<BoardMember>();
    public DbSet<BoardList> BoardLists => Set<BoardList>();
    public DbSet<Tag> Tags => Set<Tag>();

 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("Boards");

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(BoardsDbContext).Assembly);
    }
}
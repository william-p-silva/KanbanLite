

using KanbanLite.Boards.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanbanLite.Boards.Infrastructure.Data.Configuration;

internal class BoardListConfiguration : IEntityTypeConfiguration<BoardList>
{
    public void Configure(EntityTypeBuilder<BoardList> b)
    {
        b.ToTable("BoardLists");

        b.HasKey(l => l.Id);
        b.Property(x => x.Id)
            .ValueGeneratedNever();

        b.Property(l => l.BoardId)
            .IsRequired();
        b.HasIndex(l => l.BoardId).IsUnique();

        b.Property(l => l.Title)
            .IsRequired()
            .HasMaxLength(150);

        b.Property(l => l.Description)
            .IsRequired(false)
            .HasMaxLength(1000);

        b.Property(l => l.Position)
            .HasPrecision(18, 4)
            .IsRequired();

        b.Property(l => l.IsFixed)
            .IsRequired();

        b.Property(l => l.Color)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        b.Property(b => b.ArchivedAt)
            .IsRequired(false);

        b.Property(b => b.CreatedAt)
            .IsRequired();

        b.Property(b => b.DeletedAt)
            .IsRequired(false);
    }
}

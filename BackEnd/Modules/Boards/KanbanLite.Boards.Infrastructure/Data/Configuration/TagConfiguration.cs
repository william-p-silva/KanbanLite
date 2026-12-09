
using KanbanLite.Boards.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanbanLite.Boards.Infrastructure.Data.Configuration;

internal class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> b)
    {
        b.ToTable("Tags");

        b.HasKey(t => t.Id);
        b.Property(x => x.Id)
            .ValueGeneratedNever();

        b.Property(t => t.BoardId)
            .IsRequired();
        b.HasIndex(t => t.BoardId).IsUnique();

        b.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(150);

        b.Property(t => t.Color)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        b.Property(t => t.IsFixed)
            .IsRequired();

        b.Property(b => b.CreatedAt)
            .IsRequired();

        b.Property(b => b.DeletedAt)
            .IsRequired(false);
    }
}

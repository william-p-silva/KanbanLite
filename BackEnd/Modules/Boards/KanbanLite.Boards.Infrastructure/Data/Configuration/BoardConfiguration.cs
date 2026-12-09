
using KanbanLite.Boards.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanbanLite.Boards.Infrastructure.Data.Configuration;

internal class BoardConfiguration : IEntityTypeConfiguration<Board>
{
    public void Configure(EntityTypeBuilder<Board> b)
    {
        b.ToTable("Boards");

        b.HasKey(b => b.Id);
        b.Property(x => x.Id)
            .ValueGeneratedNever();

        b.Property(b => b.OrganizationId)
            .IsRequired(false);
        b.HasIndex(b => b.OrganizationId);

        b.Property(b => b.Title)
            .HasMaxLength(150)
            .IsRequired();

        b.Property(b => b.Description)
            .HasMaxLength(1000)
            .IsRequired();

        b.Property(b => b.Status)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        b.Property(b => b.Visibility)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        b.Property(b => b.CoverColor)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        b.Property(b => b.UpdatedAt)
            .IsRequired(false);

        b.Property(b => b.CreatedAt)
            .IsRequired();

        b.Property(b => b.DeletedAt)
            .IsRequired(false);

        b.HasMany(b => b.Invitations)
            .WithOne()
            .HasForeignKey(b => b.BoardId);
        b.Navigation(i => i.Invitations)
            .HasField("_invitations")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        b.HasMany(b => b.BoardLists)
            .WithOne()
            .HasForeignKey(l => l.BoardId);
        b.Navigation(b => b.BoardLists)
            .HasField("_boardLists")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        b.HasMany(b => b.Members)
            .WithOne()
            .HasForeignKey(b => b.BoardId);
        b.Navigation(m => m.Members)
            .HasField("_members")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        b.HasMany(b => b.Tags)
            .WithOne()
            .HasForeignKey(t => t.BoardId);
        b.Navigation(b => b.Tags)
            .HasField("_tags")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        b.Ignore(b => b.DomainEvents);
    }
}
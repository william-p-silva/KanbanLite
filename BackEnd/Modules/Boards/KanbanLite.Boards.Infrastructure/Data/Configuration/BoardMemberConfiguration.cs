

using KanbanLite.Boards.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanbanLite.Boards.Infrastructure.Data.Configuration;

internal class BoardMemberConfiguration : IEntityTypeConfiguration<BoardMember>
{
    public void Configure(EntityTypeBuilder<BoardMember> b)
    {
        b.ToTable("BoardMembers");

        b.HasKey(m => m.Id);
        b.Property(x => x.Id)
            .ValueGeneratedNever();

        b.Property(m => m.UserId)
            .IsRequired();

        b.Property(m => m.BoardId)
            .IsRequired();

        b.HasIndex(m => new { m.UserId, m.BoardId }).IsUnique();

        b.Property(m => m.Role)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        b.Property(m => m.IsFavorite)
            .IsRequired();

        b.Property(b => b.CreatedAt)
            .IsRequired();

        b.Property(b => b.DeletedAt)
            .IsRequired(false);
    }
}
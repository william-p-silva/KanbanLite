

using KanbanLite.Cards.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanbanLite.Cards.Infrastructure.Data.Configuration;

internal class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> b)
    {
        b.ToTable("Comments");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id)
            .ValueGeneratedNever();

        b.Property(x => x.CreatedAt)
            .IsRequired();

        b.Property(x => x.AuthorBoardMemberId)
            .IsRequired();
        b.HasIndex(x => x.AuthorBoardMemberId);

        b.Property(x => x.CardId)
            .IsRequired();
        b.HasIndex(x => x.CardId);

        b.Property(x => x.Content)
            .IsRequired()
            .HasMaxLength(3000);

        b.Property(x => x.UpdatedAt)
            .IsRequired(false);

        b.Property(x => x.DeletedAt)
            .IsRequired(false);
    }
}

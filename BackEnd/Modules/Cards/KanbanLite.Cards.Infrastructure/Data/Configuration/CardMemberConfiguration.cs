

using KanbanLite.Cards.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanbanLite.Cards.Infrastructure.Data.Configuration;

internal class CardMemberConfiguration : IEntityTypeConfiguration<CardMember>
{
    public void Configure(EntityTypeBuilder<CardMember> b)
    {
        b.ToTable("CardMembers");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id)
            .ValueGeneratedNever();

        b.Property(x => x.BoardMemberId)
            .IsRequired();

        b.Property(x => x.CardId)
            .IsRequired();

        b.HasIndex(x => new { x.CardId, x.BoardMemberId }).IsUnique();

        b.Property(x => x.DeletedAt)
            .IsRequired(false);

        b.Property(c => c.CreatedAt)
            .IsRequired();
    }
}

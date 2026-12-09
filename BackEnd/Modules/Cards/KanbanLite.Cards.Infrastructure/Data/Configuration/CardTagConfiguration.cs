
using KanbanLite.Cards.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanbanLite.Cards.Infrastructure.Data.Configuration;

internal class CardTagConfiguration : IEntityTypeConfiguration<CardTag>
{
    public void Configure(EntityTypeBuilder<CardTag> b)
    {
        b.ToTable("CardTags");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id)
            .ValueGeneratedNever();

        b.Property(x => x.CreatedAt)
            .IsRequired();

        b.Property(x => x.TagId)
            .IsRequired();
        b.HasIndex(x => x.TagId);

        b.Property(x => x.CardId)
            .IsRequired();
        b.HasIndex(x => x.CardId);

        b.Property(x => x.DeletedAt)
            .IsRequired(false);
    }
}

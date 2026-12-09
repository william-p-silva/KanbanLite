

using KanbanLite.Cards.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanbanLite.Cards.Infrastructure.Data.Configuration;

internal class CardConfiguration : IEntityTypeConfiguration<Card>
{
    public void Configure(EntityTypeBuilder<Card> b)
    {
        b.ToTable("Cards");

        b.HasKey(c => c.Id);
        b.Property(x => x.Id)
            .ValueGeneratedNever();

        b.Property(c => c.BoardListId)
            .IsRequired();
        b.HasIndex(c => c.BoardListId);

        b.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(150);

        b.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(4000);

        b.Property(x => x.Position)
            .IsRequired()
            .HasPrecision(18, 4);

        b.Property(c => c.Color)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        b.Property(x => x.IsCompleted)
            .IsRequired()
            .HasDefaultValue(false);

        b.Property(x => x.ArchivedAt)
            .IsRequired(false);

        b.Property(x => x.CompletedAt)
            .IsRequired(false);

        b.Property(x => x.DueDate)
            .IsRequired(false);

        b.Property(x => x.UpdatedAt)
            .IsRequired(false);

        b.Property(x => x.DeletedAt)
            .IsRequired(false);

        b.Property(c => c.CreatedAt)
            .IsRequired();

        b.HasMany(c => c.CardMembers)
            .WithOne()
            .HasForeignKey(m => m.CardId);
        b.Navigation(c => c.CardMembers)
            .HasField("_cardMembers")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        b.HasMany(c => c.CardTags)
            .WithOne()
            .HasForeignKey(m => m.CardId);
        b.Navigation(c => c.CardTags)
            .HasField("_cardTags")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        b.HasMany(c => c.Comments)
            .WithOne()
            .HasForeignKey(m => m.CardId);
        b.Navigation(c => c.Comments)
            .HasField("_comments")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        b.HasMany(c => c.Attachments)
            .WithOne()
            .HasForeignKey(m => m.CardId);
        b.Navigation(c => c.Attachments)
            .HasField("_attachments")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        b.Ignore(c => c.DomainEvents);
    }
}

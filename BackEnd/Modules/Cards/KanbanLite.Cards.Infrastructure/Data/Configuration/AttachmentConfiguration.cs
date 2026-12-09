
using KanbanLite.Cards.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanbanLite.Cards.Infrastructure.Data.Configuration;

internal class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> b)
    {
        b.ToTable("Attachments");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id)
            .ValueGeneratedNever();

        b.Property(x => x.CardId)
            .IsRequired();
        b.HasIndex(x => x.CardId);

        b.Property(x => x.UploadedByBoardMemberId)
            .IsRequired();
        b.HasIndex(x => x.UploadedByBoardMemberId);

        b.Property(x => x.FileName)
            .IsRequired()
            .HasMaxLength(255);

        b.Property(x => x.ContentType)
            .IsRequired()
            .HasMaxLength(150);

        b.Property(x => x.StorageKey)
            .IsRequired()
            .HasMaxLength(500);

        b.Property(x => x.SizeBytes)
            .IsRequired()
            .HasPrecision(18, 0);

        b.Property(x => x.DeletedAt)
            .IsRequired(false);

        b.Property(x => x.CreatedAt)
            .IsRequired();
    }
}

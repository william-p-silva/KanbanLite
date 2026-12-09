

using KanbanLite.Notifications.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanbanLite.Notifications.Infrastructure.Data.Configuration;

internal class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");

        builder.HasKey(n => n.Id);
        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(n => n.UserId)
            .IsRequired();
        builder.HasIndex(n => n.UserId)
            .IsUnique();

        builder.Property(n => n.Payload)
            .IsRequired()
            .HasMaxLength(6000);

        builder.Property(n => n.Type)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(u => u.CreatedAt)
            .IsRequired(true);

        builder.Property(u => u.ReadAt)
            .IsRequired(false);
    }
}

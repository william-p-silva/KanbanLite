
using KanbanLite.Organizations.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanbanLite.Organizations.Infrastructure.Data.Configuration;

internal class OrganizationMemberConfiguration : IEntityTypeConfiguration<OrganizationMember>
{
    public void Configure(EntityTypeBuilder<OrganizationMember> builder)
    {
        builder.ToTable("OrganizationMembers");

        builder.HasKey(m => m.Id);
        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.HasIndex(m => new { m.OrganizationId, m.UserId }).IsUnique();

        builder.Property(m => m.OrganizationId)
            .IsRequired();

        builder.Property(m => m.UserId)
            .IsRequired();

        builder.Property(m => m.Role)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(m => m.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(m => m.IsFavorite)
            .IsRequired();

        builder.Property(m => m.DeletedAt)
            .IsRequired(false);

        builder.Property(m => m.CreatedAt)
            .IsRequired();
    }
}

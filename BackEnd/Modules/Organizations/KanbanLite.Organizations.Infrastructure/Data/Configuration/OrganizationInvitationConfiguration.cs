
using KanbanLite.Organizations.Domain.Entity;
using KanbanLite.SharedKernel.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanbanLite.Organizations.Infrastructure.Data.Configuration;

internal class OrganizationInvitationConfiguration : IEntityTypeConfiguration<OrganizationInvitation>
{
    public void Configure(EntityTypeBuilder<OrganizationInvitation> builder)
    {
        builder.ToTable("OrganizationInvitations");

        builder.HasKey(i => i.Id);
        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(i => i.OrganizationId)
            .IsRequired();
        builder.HasIndex(i => i.OrganizationId);

        builder.Property(i => i.InvitedByUserId)
            .IsRequired();
        builder.HasIndex(i => i.InvitedByUserId);

        builder.Property(i => i.Email)
            .HasConversion(
                email => email.Value,
                value => Email.Create(value))
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(i => i.Role)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(i => i.TokenHash)
            .IsRequired()
            .HasMaxLength(255);
        builder.HasIndex(i => i.TokenHash)
            .IsUnique();

        builder.Property(i => i.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(i => i.ExpiresAt)
            .IsRequired();

        builder.Property(i => i.RespondedAt)
            .IsRequired(false);

        builder.Property(i => i.CreatedAt)
            .IsRequired();
    }
}

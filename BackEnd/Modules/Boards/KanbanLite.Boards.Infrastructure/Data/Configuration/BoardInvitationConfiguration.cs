

using KanbanLite.Boards.Domain.Entity;
using KanbanLite.SharedKernel.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KanbanLite.Boards.Infrastructure.Data.Configuration;

internal class BoardInvitationConfiguration : IEntityTypeConfiguration<BoardInvitation>
{
    public void Configure(EntityTypeBuilder<BoardInvitation> b)
    {
        b.ToTable("BoardInvitations");

        b.HasIndex(i => i.Id);
        b.Property(x => x.Id)
            .ValueGeneratedNever();

        b.Property(i => i.BoardId)
            .IsRequired();
        b.HasIndex(i => i.BoardId);

        b.Property(i => i.InvitedByBoardMemberId)
            .IsRequired();
        b.HasIndex(i => i.InvitedByBoardMemberId);

        b.Property(i => i.Email)
            .HasConversion(
                name => name.Value,
                value => Email.Create(value))
            .IsRequired()
            .HasMaxLength(250);

        b.Property(i => i.Role)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        b.Property(i => i.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        b.Property(i => i.TokenHash)
            .IsRequired()
            .HasMaxLength(255);

        b.Property(b => b.ExpiresAt)
            .IsRequired();

        b.Property(b => b.CreatedAt)
            .IsRequired();

        b.Property(b => b.RespondedAt)
            .IsRequired(false);
    }
}

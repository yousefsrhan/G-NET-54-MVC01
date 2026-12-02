using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerGym.Presentation.Data.Models;

namespace PowerGym.Presentation.Data.Configurations;

public class MemberSessionConfiguration : IEntityTypeConfiguration<MemberSession>
{
    public void Configure(EntityTypeBuilder<MemberSession> builder)
    {
        // Composite PK يمنع العضو يحجز نفس الحصة مرتين
        builder.HasKey(ms => new { ms.MemberId, ms.SessionId });

        builder.Property(ms => ms.BookingDate)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        builder.Property(ms => ms.IsAttended)
               .IsRequired()
               .HasDefaultValue(false);

        builder.Property(ms => ms.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        builder.Property(ms => ms.LastUpdatedAt);

        builder.HasOne(ms => ms.Member)
               .WithMany(m => m.MemberSessions)
               .HasForeignKey(ms => ms.MemberId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ms => ms.Session)
               .WithMany(s => s.MemberSessions)
               .HasForeignKey(ms => ms.SessionId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
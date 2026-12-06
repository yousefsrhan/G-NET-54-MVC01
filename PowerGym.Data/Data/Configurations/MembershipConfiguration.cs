using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Data.Configurations;

public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.HasKey(ms => ms.Id);

        builder.Property(ms => ms.StartDate)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        builder.Property(ms => ms.EndDate)
               .IsRequired();

        builder.Property(ms => ms.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        builder.Property(ms => ms.UpdatedAt);

        builder.HasIndex(ms => new { ms.MemberId, ms.EndDate });

        builder.ToTable(tb =>
        {
            tb.HasCheckConstraint("CK_Memberships_EndDate", "EndDate > StartDate");
        });

        builder.HasOne(ms => ms.Member)
               .WithMany(m => m.Memberships)
               .HasForeignKey(ms => ms.MemberId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ms => ms.Plan)
               .WithMany(p => p.Memberships)
               .HasForeignKey(ms => ms.PlanId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

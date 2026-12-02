using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerGym.Presentation.Data.Models;

namespace PowerGym.Presentation.Data.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
               .IsRequired()
               .HasColumnType("varchar")
               .HasMaxLength(50);

        builder.Property(p => p.Description)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(p => p.DurationDays)
               .IsRequired();

        builder.Property(p => p.Price)
               .IsRequired()
               .HasPrecision(10, 2);

        builder.Property(p => p.IsActive)
               .IsRequired();

        builder.Property(p => p.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        builder.Property(p => p.LastUpdatedAt);

        builder.ToTable(tb =>
        {
            tb.HasCheckConstraint("PlanDurationCheck", "DurationDays BETWEEN 1 AND 365");
        });
    }
}
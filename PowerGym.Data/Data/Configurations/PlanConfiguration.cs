using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Data.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
               .IsRequired()
               .HasColumnType("nvarchar")
               .HasMaxLength(50);

        builder.Property(p => p.Description)
               .IsRequired()
               .HasColumnType("nvarchar")
               .HasMaxLength(200);

        builder.Property(p => p.DurationDays)
               .IsRequired();

        builder.Property(p => p.Price)
               .IsRequired()
               .HasPrecision(10, 2);

        builder.Property(p => p.IsActive)
               .IsRequired()
               .HasDefaultValue(true);

        builder.Property(p => p.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        builder.Property(p => p.UpdatedAt);

        builder.ToTable(tb =>
        {
            tb.HasCheckConstraint("CK_Plans_DurationDays", "DurationDays BETWEEN 1 AND 365");
        });
    }
}

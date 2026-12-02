using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerGym.Presentation.Data.Models;

namespace PowerGym.Presentation.Data.Configurations;

public class HealthRecordConfiguration : IEntityTypeConfiguration<HealthRecord>
{
    public void Configure(EntityTypeBuilder<HealthRecord> builder)
    {
        builder.HasKey(hr => hr.Id);

        builder.Property(hr => hr.Height)
               .IsRequired()
               .HasPrecision(5, 2);

        builder.Property(hr => hr.Weight)
               .IsRequired()
               .HasPrecision(5, 2);

        builder.Property(hr => hr.BloodType)
               .IsRequired()
               .HasColumnType("varchar")
               .HasMaxLength(5);

        builder.Property(hr => hr.Notes)
               .HasMaxLength(500);

        builder.Property(hr => hr.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        builder.Property(hr => hr.LastUpdatedAt);
    }
}
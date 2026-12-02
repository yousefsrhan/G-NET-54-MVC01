using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerGym.Presentation.Data.Models;

namespace PowerGym.Presentation.Data.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Description)
               .IsRequired()
               .HasMaxLength(500);

        builder.Property(s => s.Capacity)
               .IsRequired();

        builder.Property(s => s.StartDate)
               .IsRequired();

        builder.Property(s => s.EndDate)
               .IsRequired();

        builder.Property(s => s.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        builder.Property(s => s.LastUpdatedAt);

        // Check Constraints على مستوى SQL Server
        builder.ToTable(tb =>
        {
            tb.HasCheckConstraint("SessionCapacityCheck", "Capacity BETWEEN 1 AND 25");
            tb.HasCheckConstraint("SessionEndDateCheck", "EndDate > StartDate");
        });

        // 1 : Many Relationships
        builder.HasOne(s => s.Category)
               .WithMany(c => c.Sessions)
               .HasForeignKey(s => s.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Trainer)
               .WithMany(t => t.Sessions)
               .HasForeignKey(s => s.TrainerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Data.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Description)
               .IsRequired()
               .HasColumnType("nvarchar")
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

        builder.Property(s => s.UpdatedAt);

        builder.HasIndex(s => s.StartDate);

        builder.ToTable(tb =>
        {
            tb.HasCheckConstraint("CK_Sessions_Capacity", "Capacity BETWEEN 1 AND 25");
            tb.HasCheckConstraint("CK_Sessions_EndDate", "EndDate > StartDate");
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

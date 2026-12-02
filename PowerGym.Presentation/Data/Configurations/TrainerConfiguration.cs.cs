using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerGym.Presentation.Data.Models;

namespace PowerGym.Presentation.Data.Configurations;

public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
{
    public void Configure(EntityTypeBuilder<Trainer> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
               .IsRequired()
               .HasColumnType("varchar")
               .HasMaxLength(50);

        builder.Property(t => t.Email)
               .IsRequired()
               .HasColumnType("varchar")
               .HasMaxLength(100);

        builder.Property(t => t.Phone)
               .IsRequired()
               .HasColumnType("varchar")
               .HasMaxLength(11);

        builder.HasIndex(t => t.Email).IsUnique();
        builder.HasIndex(t => t.Phone).IsUnique();

        builder.Property(t => t.Gender)
               .IsRequired()
               .HasColumnType("varchar")
               .HasMaxLength(10);

        builder.Property(t => t.Specialty)
               .IsRequired()
               .HasConversion<string>()
               .HasMaxLength(30);

        builder.Property(t => t.HireDate)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        builder.Property(t => t.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        builder.Property(t => t.LastUpdatedAt);

        // Owned Entity
        builder.OwnsOne(t => t.Address, addressBuilder =>
        {
            addressBuilder.Property(a => a.BuildingNumber)
                          .HasColumnName("BuildingNumber")
                          .IsRequired();

            addressBuilder.Property(a => a.Street)
                          .HasColumnName("Street")
                          .HasColumnType("varchar")
                          .HasMaxLength(100)
                          .IsRequired();

            addressBuilder.Property(a => a.City)
                          .HasColumnName("City")
                          .HasColumnType("varchar")
                          .HasMaxLength(50)
                          .IsRequired();
        });
    }
}
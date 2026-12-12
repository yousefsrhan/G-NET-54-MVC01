using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Data.Configurations;

public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
{
    public void Configure(EntityTypeBuilder<Trainer> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
               .IsRequired()
               .HasColumnType("nvarchar")
               .HasMaxLength(50);

        builder.Property(t => t.Email)
               .IsRequired()
               .HasColumnType("varchar")
               .HasMaxLength(100);

        builder.Property(t => t.Phone)
               .IsRequired()
               .HasColumnType("varchar")
               .HasMaxLength(11);

        builder.HasIndex(t => t.Email).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(t => t.Phone).IsUnique().HasFilter("[IsDeleted] = 0");

        builder.Property(t => t.Gender)
               .IsRequired()
               .HasColumnType("varchar")
               .HasMaxLength(10);

        builder.Property(t => t.Specialty)
               .IsRequired()
               .HasConversion<string>()
               .HasColumnType("varchar")
               .HasMaxLength(30);

        builder.Property(t => t.HireDate)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        builder.Property(t => t.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        builder.Property(t => t.UpdatedAt);

        // Owned Entity: Address
        builder.OwnsOne(t => t.Address, addressBuilder =>
        {
            addressBuilder.Property(a => a.BuildingNumber)
                          .HasColumnName("BuildingNumber")
                          .IsRequired();

            addressBuilder.Property(a => a.Street)
                          .HasColumnName("Street")
                          .HasColumnType("nvarchar")
                          .HasMaxLength(30)
                          .IsRequired();

            addressBuilder.Property(a => a.City)
                          .HasColumnName("City")
                          .HasColumnType("nvarchar")
                          .HasMaxLength(30)
                          .IsRequired();
        });

        builder.ToTable(tb =>
        {
            tb.HasCheckConstraint(
                "CK_Trainers_EgyptianPhone",
                "Phone LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
        });
    }
}

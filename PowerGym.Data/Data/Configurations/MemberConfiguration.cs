using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Data.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name)
               .IsRequired()
               .HasColumnType("nvarchar")
               .HasMaxLength(50);

        builder.Property(m => m.Email)
               .IsRequired()
               .HasColumnType("varchar")
               .HasMaxLength(100);

        builder.Property(m => m.Phone)
               .IsRequired()
               .HasColumnType("varchar")
               .HasMaxLength(11);

        builder.HasIndex(m => m.Email).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(m => m.Phone).IsUnique().HasFilter("[IsDeleted] = 0");

        builder.Property(m => m.Gender)
               .IsRequired()
               .HasColumnType("varchar")
               .HasMaxLength(10);

        builder.Property(m => m.Photo)
               .HasColumnType("nvarchar")
               .HasMaxLength(255);

        builder.Property(m => m.JoinDate)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        builder.Property(m => m.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        builder.Property(m => m.UpdatedAt);

        // Owned Entity: Address
        builder.OwnsOne(m => m.Address, addressBuilder =>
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

        // 1 : 1 Relationship with HealthRecord (Shared PK)
        builder.HasOne(m => m.HealthRecord)
               .WithOne(hr => hr.Member)
               .HasForeignKey<HealthRecord>(hr => hr.Id)
               .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable(tb =>
        {
            tb.HasCheckConstraint(
                "CK_Members_EgyptianPhone",
                "Phone LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
        });
    }
}

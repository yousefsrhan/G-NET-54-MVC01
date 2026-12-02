using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerGym.Presentation.Data.Models;

namespace PowerGym.Presentation.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.CategoryName)
               .IsRequired()
               .HasColumnType("varchar")
               .HasMaxLength(50);

        builder.HasIndex(c => c.CategoryName).IsUnique();

        builder.Property(c => c.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        builder.Property(c => c.LastUpdatedAt);
    }
}
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Data;

public class PowerGymDbContext : DbContext
{
    public PowerGymDbContext(DbContextOptions<PowerGymDbContext> options)
        : base(options)
    {
    }

    public DbSet<Plan> Plans { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<HealthRecord> HealthRecords { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Membership> Memberships { get; set; }
    public DbSet<MemberSession> MemberSessions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PowerGymDbContext).Assembly);

        // Soft delete: every entity deriving from BaseEntity is hidden once IsDeleted is set.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType)) continue;

            var parameter = Expression.Parameter(entityType.ClrType, "e");
            var body = Expression.Equal(
                Expression.Property(parameter, nameof(BaseEntity.IsDeleted)),
                Expression.Constant(false));

            modelBuilder.Entity(entityType.ClrType)
                        .HasQueryFilter(Expression.Lambda(body, parameter));
        }
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplySoftDelete();
        ApplyAuditInfo();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ApplySoftDelete();
        ApplyAuditInfo();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ApplySoftDelete()
    {
        var now = DateTime.Now;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State != EntityState.Deleted) continue;

            entry.State = EntityState.Modified;
            entry.Entity.IsDeleted = true;
            entry.Entity.DeletedAt = now;
        }

        // Owned types share the owner's table. Removing the owner leaves the owned entry in the
        // Deleted state, and EF then nulls those columns on the shared row, which violates their
        // required constraint. A soft delete must leave the owned values untouched.
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Metadata.IsOwned() && entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Unchanged;
            }
        }
    }

    private void ApplyAuditInfo()
    {
        var now = DateTime.Now;

        foreach (var entry in ChangeTracker.Entries<IAuditable>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity.CreatedAt == default)
                    {
                        entry.Entity.CreatedAt = now;
                    }

                    entry.Entity.UpdatedAt = null;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    entry.Property(e => e.CreatedAt).IsModified = false;
                    break;
            }
        }
    }
}

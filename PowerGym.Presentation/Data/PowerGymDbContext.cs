using Microsoft.EntityFrameworkCore;
using PowerGym.Presentation.Data.Models;

namespace PowerGym.Presentation.Data;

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
    }
}
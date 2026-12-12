using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
using PowerGym.DataAccess.Repositories;
using PowerGym.Tests.TestSupport;

namespace PowerGym.Tests.Repositories;

public class MemberRepositoryTests
{
    [Fact]
    public async Task GetWithHealthRecord_LoadsHealthRecord()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new MemberRepository(context);
        var member = new Member
        {
            Name = "Ahmed",
            Email = "ahmed@test.com",
            Phone = "01000000000",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Gender = "Male",
            JoinDate = DateTime.Now,
            Address = new Address { BuildingNumber = 1, Street = "Main St", City = "Cairo" },
            HealthRecord = new HealthRecord
            {
                Height = 175,
                Weight = 75,
                BloodType = "O+",
                Notes = "Fit"
            }
        };
        context.Members.Add(member);
        await context.SaveChangesAsync();

        // Detach so GetWithHealthRecord materializes from the store (genuine Include fixup).
        context.ChangeTracker.Clear();

        // Act
        var result = await repo.GetWithHealthRecord(member.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(member.Id, result.Id);
        Assert.NotNull(result.HealthRecord);
        Assert.Equal("O+", result.HealthRecord.BloodType);
        Assert.Equal("Fit", result.HealthRecord.Notes);
    }

    [Fact]
    public async Task GetForDetails_LoadsHealthRecordAndMembershipsWithPlan()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new MemberRepository(context);
        var plan = new Plan { Name = "Gold", Description = "Gold plan", DurationDays = 30, Price = 500m, IsActive = true };
        var member = new Member
        {
            Name = "Sara",
            Email = "sara@test.com",
            Phone = "01100000000",
            DateOfBirth = new DateOnly(1992, 2, 2),
            Gender = "Female",
            JoinDate = DateTime.Now,
            Address = new Address { BuildingNumber = 2, Street = "2nd St", City = "Giza" },
            HealthRecord = new HealthRecord { Height = 160, Weight = 55, BloodType = "A+", Notes = null }
        };
        context.Members.Add(member);
        context.Plans.Add(plan);
        context.SaveChanges();

        var memberId = member.Id;

        var membership = new Membership
        {
            MemberId = member.Id,
            PlanId = plan.Id,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30)
        };
        context.Memberships.Add(membership);
        context.SaveChanges();

        context.ChangeTracker.Clear();

        // Act
        var result = await repo.GetForDetails(memberId);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.HealthRecord);
        Assert.Equal("A+", result.HealthRecord.BloodType);
        Assert.NotNull(result.Memberships);
        Assert.Single(result.Memberships);
        var ms = Assert.Single(result.Memberships);
        Assert.NotNull(ms.Plan);
        Assert.Equal("Gold", ms.Plan.Name);
    }

    [Fact]
    public async Task Delete_DoesNotRemoveOwnedAddress()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new MemberRepository(context);
        var member = new Member
        {
            Name = "Hana",
            Email = "hana@test.com",
            Phone = "01222222222",
            DateOfBirth = new DateOnly(1992, 6, 6),
            Gender = "Female",
            JoinDate = DateTime.Now,
            Address = new Address { BuildingNumber = 6, Street = "6th St", City = "Tanta" },
            HealthRecord = new HealthRecord { Height = 160, Weight = 55, BloodType = "AB+", Notes = null }
        };
        context.Members.Add(member);
        await context.SaveChangesAsync();

        var memberId = member.Id;
        context.ChangeTracker.Clear();

        var memberToDelete = await repo.GetById(memberId);
        Assert.NotNull(memberToDelete);

        // Act
        repo.Delete(memberToDelete);
        await repo.SaveChanges();
        context.ChangeTracker.Clear();

        // Assert the address values survived the soft delete
        var deleted = await context.Members
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => m.Id == memberId);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDeleted);
        Assert.Equal(6, deleted.Address.BuildingNumber);
        Assert.Equal("6th St", deleted.Address.Street);
        Assert.Equal("Tanta", deleted.Address.City);
    }

    [Fact]
    public async Task Delete_ThrowsWhenMembershipsExist()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new MemberRepository(context);
        var plan = new Plan { Name = "Silver", Description = "Silver", DurationDays = 30, Price = 300m, IsActive = true };
        var member = new Member
        {
            Name = "Omar",
            Email = "omar@test.com",
            Phone = "01200000000",
            DateOfBirth = new DateOnly(1985, 3, 3),
            Gender = "Male",
            JoinDate = DateTime.Now,
            Address = new Address { BuildingNumber = 3, Street = "3rd St", City = "Alex" },
            HealthRecord = new HealthRecord { Height = 180, Weight = 80, BloodType = "B+", Notes = null }
        };
        context.Members.Add(member);
        context.SaveChanges();

        context.Plans.Add(plan);
        context.Memberships.Add(new Membership
        {
            MemberId = member.Id,
            PlanId = plan.Id,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30)
        });
        context.SaveChanges();

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => repo.Delete(member));
        Assert.Equal("Cannot delete a member that still has memberships.", ex.Message);
    }

    [Fact]
    public async Task Delete_SoftDeletesMemberAndHealthRecord()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new MemberRepository(context);
        var member = new Member
        {
            Name = "Nada",
            Email = "nada@test.com",
            Phone = "01500000000",
            DateOfBirth = new DateOnly(1988, 4, 4),
            Gender = "Female",
            JoinDate = DateTime.Now,
            Address = new Address { BuildingNumber = 4, Street = "4th St", City = "Luxor" },
            HealthRecord = new HealthRecord { Height = 165, Weight = 60, BloodType = "O-", Notes = null }
        };
        context.Members.Add(member);
        await context.SaveChangesAsync();

        // Act
        repo.Delete(member);
        var saved = await repo.SaveChanges();

        // Assert member + HealthRecord (+ owned Address cascade) were persisted.
        Assert.True(saved > 0);
        Assert.True(member.IsDeleted);
        Assert.NotNull(member.DeletedAt);

        // HealthRecord soft-deleted too (shared PK)
        var healthRecord = await context.HealthRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(hr => hr.Id == member.Id);
        Assert.NotNull(healthRecord);
        Assert.True(healthRecord.IsDeleted);
        Assert.NotNull(healthRecord.DeletedAt);
    }

    [Fact]
    public async Task Delete_HidesMemberFromGetAllAndGetById()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new MemberRepository(context);
        var member = new Member
        {
            Name = "Youssef",
            Email = "youssef@test.com",
            Phone = "01011111111",
            DateOfBirth = new DateOnly(1995, 5, 5),
            Gender = "Male",
            JoinDate = DateTime.Now,
            Address = new Address { BuildingNumber = 5, Street = "5th St", City = "Aswan" },
            HealthRecord = new HealthRecord { Height = 170, Weight = 70, BloodType = "A-", Notes = null }
        };
        context.Members.Add(member);
        await context.SaveChangesAsync();

        // Act
        repo.Delete(member);
        await repo.SaveChanges();

        // Assert hidden through normal queries (global filter applies)
        var all = await repo.GetAll();
        Assert.Empty(all);
        var byId = await repo.GetById(member.Id);
        Assert.Null(byId);

        // Still visible via IgnoreQueryFilters
        var deleted = await context.Members
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => m.Id == member.Id);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDeleted);
    }
}

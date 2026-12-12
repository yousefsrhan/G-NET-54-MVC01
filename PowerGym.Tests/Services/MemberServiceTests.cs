using Microsoft.EntityFrameworkCore;
using PowerGym.Business.Services.Members;
using PowerGym.Business.ViewModels.Members;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
using PowerGym.DataAccess.Repositories;
using PowerGym.Tests.TestSupport;

namespace PowerGym.Tests.Services;

public class MemberServiceTests
{
    private static CreateMemberViewModel NewCreateVm(string email = "ahmed@test.com", string phone = "01000000000") => new()
    {
        Name = "Ahmed Ali",
        Email = email,
        Phone = phone,
        DateOfBirth = new DateOnly(1990, 1, 1),
        Gender = "Male",
        Photo = "/images/male.jpg",
        BuildingNumber = 10,
        Street = "Main St",
        City = "Cairo",
        Height = 175m,
        Weight = 75m,
        BloodType = "O+",
        Note = "Fit"
    };

    private static Member NewMember(string email, string phone, string name, string gender = "Male") => new()
    {
        Name = name,
        Email = email,
        Phone = phone,
        DateOfBirth = new DateOnly(1990, 1, 1),
        Gender = gender,
        JoinDate = DateTime.Now,
        Address = new Address { BuildingNumber = 1, Street = "St", City = "Cairo" },
        HealthRecord = new HealthRecord { Height = 170, Weight = 70, BloodType = "A+", Notes = null }
    };

    [Fact]
    public async Task Create_Valid_PersistsMemberWithHealthRecordAndJoinDate()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var service = new MemberService(new MemberRepository(context));
        var vm = NewCreateVm();

        // Act
        var (succeeded, error) = await service.CreateAsync(vm);

        // Assert
        Assert.True(succeeded);
        Assert.Null(error);

        context.ChangeTracker.Clear();
        var member = context.Members
            .IgnoreQueryFilters()
            .Include(m => m.HealthRecord)
            .First(m => m.Email == vm.Email);

        Assert.NotEqual(default(DateTime), member.JoinDate);
        Assert.NotNull(member.HealthRecord);
        Assert.Equal(member.Id, member.HealthRecord.Id);
        Assert.Equal("Main St", member.Address.Street);

        var all = await service.GetAllAsync();
        Assert.Single(all);
        Assert.Equal(member.Id, all.Single().Id);
        Assert.Equal(vm.Name, all.Single().Name);
    }

    [Fact]
    public async Task Create_DuplicateEmail_DifferentCasing_FailsAndNothingAdded()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        context.Members.Add(NewMember("Existing@Test.com", "01000000001", "Existing Member"));
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var service = new MemberService(new MemberRepository(context));

        // Act
        var (succeeded, error) = await service.CreateAsync(NewCreateVm(email: "existing@test.com"));

        // Assert
        Assert.False(succeeded);
        Assert.NotNull(error);

        context.ChangeTracker.Clear();
        Assert.Single(context.Members.IgnoreQueryFilters());
    }

    [Fact]
    public async Task Create_DuplicatePhone_Fails()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        context.Members.Add(NewMember("a@test.com", "01000000000", "Member A"));
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var service = new MemberService(new MemberRepository(context));

        // Act
        var (succeeded, _) = await service.CreateAsync(NewCreateVm(phone: "01000000000"));

        // Assert
        Assert.False(succeeded);
    }

    [Fact]
    public async Task Create_InvalidPhone_FailsAndAddsNothing()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var service = new MemberService(new MemberRepository(context));

        // Act
        var (succeeded, _) = await service.CreateAsync(NewCreateVm(phone: "0123456789"));

        // Assert
        Assert.False(succeeded);
        Assert.Empty(context.Members.IgnoreQueryFilters());
    }

    [Fact]
    public async Task Update_Valid_SucceedsAndPersists()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var member = NewMember("keep@test.com", "01100000000", "Old Name");
        context.Members.Add(member);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var memberId = member.Id;

        var service = new MemberService(new MemberRepository(context));

        // Act
        var (succeeded, error) = await service.UpdateAsync(new EditMemberViewModel
        {
            Id = memberId,
            Name = "New Name",
            Email = "keep@test.com",
            Phone = "01100000000",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Gender = "Male",
            BuildingNumber = 1,
            Street = "St",
            City = "Cairo",
            Height = 170m,
            Weight = 70m,
            BloodType = "A+"
        });

        // Assert
        Assert.True(succeeded);
        Assert.Null(error);

        context.ChangeTracker.Clear();
        var updated = context.Members.IgnoreQueryFilters().First(m => m.Id == memberId);
        Assert.Equal("New Name", updated.Name);
        Assert.Equal("keep@test.com", updated.Email);
    }

    [Fact]
    public async Task Update_DuplicateEmailExcludingSelf_Allowed()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var member = NewMember("self@test.com", "01100000000", "Self");
        context.Members.Add(member);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var memberId = member.Id;

        var service = new MemberService(new MemberRepository(context));

        // Act
        var (succeeded, _) = await service.UpdateAsync(new EditMemberViewModel
        {
            Id = memberId,
            Name = "Renamed",
            Email = "self@test.com",
            Phone = "01100000000",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Gender = "Male",
            BuildingNumber = 1,
            Street = "St",
            City = "Cairo",
            Height = 170m,
            Weight = 70m,
            BloodType = "A+"
        });

        // Assert
        Assert.True(succeeded);
    }

    [Fact]
    public async Task Update_DuplicateOfAnotherMember_Rejected()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        context.Members.Add(NewMember("a@test.com", "01100000000", "Member A"));
        context.Members.Add(NewMember("b@test.com", "01200000000", "Member B"));
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var memberAId = context.Members.IgnoreQueryFilters().First(m => m.Email == "a@test.com").Id;

        var service = new MemberService(new MemberRepository(context));

        // Act
        var (succeeded, _) = await service.UpdateAsync(new EditMemberViewModel
        {
            Id = memberAId,
            Name = "Member A",
            Email = "b@test.com",
            Phone = "01200000000",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Gender = "Male",
            BuildingNumber = 1,
            Street = "St",
            City = "Cairo",
            Height = 170m,
            Weight = 70m,
            BloodType = "A+"
        });

        // Assert
        Assert.False(succeeded);
    }

    [Fact]
    public async Task Update_MissingId_Fails()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var service = new MemberService(new MemberRepository(context));

        // Act
        var (succeeded, error) = await service.UpdateAsync(new EditMemberViewModel
        {
            Id = 999,
            Name = "X",
            Email = "x@test.com",
            Phone = "01100000000",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Gender = "Male",
            BuildingNumber = 1,
            Street = "St",
            City = "Cairo",
            Height = 170m,
            Weight = 70m,
            BloodType = "A+"
        });

        // Assert
        Assert.False(succeeded);
        Assert.NotNull(error);
    }

    [Fact]
    public async Task Delete_BlockedByMembership_ErrorContainsMemberships()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var plan = new Plan { Name = "Gold", Description = "g", DurationDays = 30, Price = 100m, IsActive = true };
        var member = NewMember("m@test.com", "01100000000", "Member M");
        context.Members.Add(member);
        context.Plans.Add(plan);
        await context.SaveChangesAsync();

        context.Memberships.Add(new Membership
        {
            MemberId = member.Id,
            PlanId = plan.Id,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30)
        });
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var memberId = member.Id;

        var service = new MemberService(new MemberRepository(context));

        // Act
        var (succeeded, error) = await service.DeleteAsync(memberId);

        // Assert
        Assert.False(succeeded);
        Assert.Contains("memberships", error, StringComparison.OrdinalIgnoreCase);

        context.ChangeTracker.Clear();
        var notDeleted = context.Members.IgnoreQueryFilters().First(m => m.Id == memberId);
        Assert.False(notDeleted.IsDeleted);
    }

    [Fact]
    public async Task Delete_NoMembership_SoftDeletesMemberAndHealthRecord()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var member = NewMember("m@test.com", "01100000000", "Member M");
        context.Members.Add(member);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var memberId = member.Id;

        var service = new MemberService(new MemberRepository(context));

        // Act
        var (succeeded, _) = await service.DeleteAsync(memberId);

        // Assert
        Assert.True(succeeded);

        context.ChangeTracker.Clear();
        var deletedMember = context.Members.IgnoreQueryFilters().First(m => m.Id == memberId);
        Assert.True(deletedMember.IsDeleted);
        Assert.NotNull(deletedMember.DeletedAt);

        var deletedHealthRecord = context.HealthRecords.IgnoreQueryFilters().FirstOrDefault(hr => hr.Id == memberId);
        Assert.NotNull(deletedHealthRecord);
        Assert.True(deletedHealthRecord.IsDeleted);
        Assert.NotNull(deletedHealthRecord.DeletedAt);
    }

    [Fact]
    public async Task Details_PicksLatestActiveMembership()
    {
        // Arrange
        var today = DateTime.Today;
        var context = InMemoryDbFactory.Create();
        var planGold = new Plan { Name = "Gold", Description = "g", DurationDays = 30, Price = 100m, IsActive = true };
        var planPlatinum = new Plan { Name = "Platinum", Description = "p", DurationDays = 60, Price = 200m, IsActive = true };
        context.Plans.AddRange(planGold, planPlatinum);
        await context.SaveChangesAsync();

        var member = NewMember("d@test.com", "01100000000", "Member D");
        context.Members.Add(member);
        await context.SaveChangesAsync();

        context.Memberships.AddRange(
            new Membership { MemberId = member.Id, PlanId = planGold.Id, StartDate = today.AddDays(-20), EndDate = today.AddDays(10) },
            new Membership { MemberId = member.Id, PlanId = planPlatinum.Id, StartDate = today.AddDays(-40), EndDate = today.AddDays(30) });
        await context.SaveChangesAsync();

        context.ChangeTracker.Clear();
        var memberId = member.Id;

        var service = new MemberService(new MemberRepository(context));

        // Act
        var details = await service.GetDetailsAsync(memberId);

        // Assert
        Assert.NotNull(details);
        Assert.Equal("Platinum", details.PlanName);
        Assert.Equal(today.AddDays(30).Date, details.MembershipEndDate?.Date);
        Assert.Equal("1 St, Cairo", details.Address);
    }

    [Fact]
    public async Task Details_FallsBackToLatestOverallWhenNoneActive()
    {
        // Arrange
        var today = DateTime.Today;
        var context = InMemoryDbFactory.Create();
        var plan = new Plan { Name = "Silver", Description = "s", DurationDays = 30, Price = 100m, IsActive = true };
        context.Plans.Add(plan);
        await context.SaveChangesAsync();

        var member = NewMember("d2@test.com", "01100000000", "Member D2");
        context.Members.Add(member);
        await context.SaveChangesAsync();

        context.Memberships.AddRange(
            new Membership { MemberId = member.Id, PlanId = plan.Id, StartDate = today.AddDays(-60), EndDate = today.AddDays(-40) },
            new Membership { MemberId = member.Id, PlanId = plan.Id, StartDate = today.AddDays(-20), EndDate = today.AddDays(-5) });
        await context.SaveChangesAsync();

        context.ChangeTracker.Clear();
        var memberId = member.Id;

        var service = new MemberService(new MemberRepository(context));

        // Act
        var details = await service.GetDetailsAsync(memberId);

        // Assert
        Assert.NotNull(details);
        Assert.Equal("Silver", details.PlanName);
        Assert.Equal(today.AddDays(-5).Date, details.MembershipEndDate?.Date);
    }

    [Fact]
    public async Task HealthRecord_MapsNotesToNote()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var member = NewMember("h@test.com", "01100000000", "Member H");
        member.HealthRecord.Notes = "Old knee injury";
        context.Members.Add(member);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var memberId = member.Id;

        var service = new MemberService(new MemberRepository(context));

        // Act
        var record = await service.GetHealthRecordAsync(memberId);

        // Assert
        Assert.NotNull(record);
        Assert.Equal(memberId, record.MemberId);
        Assert.Equal("Member H", record.MemberName);
        Assert.Equal("Old knee injury", record.Note);
    }
}

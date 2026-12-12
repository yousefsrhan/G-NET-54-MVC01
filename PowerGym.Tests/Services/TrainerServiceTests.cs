using Microsoft.EntityFrameworkCore;
using PowerGym.Business.Services.Trainers;
using PowerGym.Business.ViewModels.Trainers;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
using PowerGym.DataAccess.Entities.Enums;
using PowerGym.DataAccess.Repositories;
using PowerGym.Tests.TestSupport;

namespace PowerGym.Tests.Services;

public class TrainerServiceTests
{
    private static CreateTrainerViewModel NewCreateVm(string email = "ahmed@test.com", string phone = "01000000000") => new()
    {
        Name = "Ahmed Ali",
        Email = email,
        Phone = phone,
        DateOfBirth = new DateOnly(1990, 1, 1),
        Gender = "Male",
        BuildingNumber = 10,
        Street = "Main St",
        City = "Cairo",
        Specialty = Specialty.Boxing
    };

    private static Trainer NewTrainer(string email, string phone, string name, Specialty specialty = Specialty.GeneralFitness) => new()
    {
        Name = name,
        Email = email,
        Phone = phone,
        DateOfBirth = new DateOnly(1990, 1, 1),
        Gender = "Male",
        Address = new Address { BuildingNumber = 1, Street = "St", City = "Cairo" },
        Specialty = specialty,
        HireDate = DateTime.Now
    };

    [Fact]
    public async Task Create_Valid_PersistsTrainerWithHireDateAddressAndSpecialty()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var service = new TrainerService(new TrainerRepository(context));
        var vm = NewCreateVm();

        // Act
        var (succeeded, error) = await service.CreateAsync(vm);

        // Assert
        Assert.True(succeeded);
        Assert.Null(error);

        context.ChangeTracker.Clear();
        var trainer = context.Trainers.IgnoreQueryFilters().First(t => t.Email == vm.Email);

        Assert.NotEqual(default(DateTime), trainer.HireDate);
        Assert.Equal("Main St", trainer.Address.Street);
        Assert.Equal("Cairo", trainer.Address.City);
        Assert.Equal(Specialty.Boxing, trainer.Specialty);

        var all = await service.GetAllAsync();
        Assert.Single(all);
        Assert.Equal(vm.Name, all.Single().Name);
        Assert.Equal(Specialty.Boxing, all.Single().Specialty);
    }

    [Fact]
    public async Task Create_DuplicateEmail_DifferentCasing_FailsAndNothingAdded()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        context.Trainers.Add(NewTrainer("Existing@Test.com", "01000000001", "Existing Trainer"));
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var service = new TrainerService(new TrainerRepository(context));

        // Act
        var (succeeded, error) = await service.CreateAsync(NewCreateVm(email: "existing@test.com"));

        // Assert
        Assert.False(succeeded);
        Assert.NotNull(error);

        context.ChangeTracker.Clear();
        Assert.Single(context.Trainers.IgnoreQueryFilters());
    }

    [Fact]
    public async Task Create_DuplicatePhone_Fails()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        context.Trainers.Add(NewTrainer("a@test.com", "01000000000", "Trainer A"));
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var service = new TrainerService(new TrainerRepository(context));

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
        var service = new TrainerService(new TrainerRepository(context));

        // Act
        var (succeeded, _) = await service.CreateAsync(NewCreateVm(phone: "0123456789"));

        // Assert
        Assert.False(succeeded);
        Assert.Empty(context.Trainers.IgnoreQueryFilters());
    }

    [Fact]
    public async Task Update_Valid_SucceedsAndPersists()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var trainer = NewTrainer("keep@test.com", "01100000000", "Old Name");
        context.Trainers.Add(trainer);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var trainerId = trainer.Id;

        var service = new TrainerService(new TrainerRepository(context));

        // Act
        var (succeeded, error) = await service.UpdateAsync(new EditTrainerViewModel
        {
            Id = trainerId,
            Name = "New Name",
            Email = "keep@test.com",
            Phone = "01100000000",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Gender = "Male",
            BuildingNumber = 1,
            Street = "St",
            City = "Cairo",
            Specialty = Specialty.Yoga
        });

        // Assert
        Assert.True(succeeded);
        Assert.Null(error);

        context.ChangeTracker.Clear();
        var updated = context.Trainers.IgnoreQueryFilters().First(t => t.Id == trainerId);
        Assert.Equal("New Name", updated.Name);
        Assert.Equal(Specialty.Yoga, updated.Specialty);
    }

    [Fact]
    public async Task Update_DuplicateEmailExcludingSelf_Allowed()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var trainer = NewTrainer("self@test.com", "01100000000", "Self");
        context.Trainers.Add(trainer);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var trainerId = trainer.Id;

        var service = new TrainerService(new TrainerRepository(context));

        // Act
        var (succeeded, _) = await service.UpdateAsync(new EditTrainerViewModel
        {
            Id = trainerId,
            Name = "Renamed",
            Email = "self@test.com",
            Phone = "01100000000",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Gender = "Male",
            BuildingNumber = 1,
            Street = "St",
            City = "Cairo",
            Specialty = Specialty.Yoga
        });

        // Assert
        Assert.True(succeeded);
    }

    [Fact]
    public async Task Update_MissingId_Fails()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var service = new TrainerService(new TrainerRepository(context));

        // Act
        var (succeeded, error) = await service.UpdateAsync(new EditTrainerViewModel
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
            Specialty = Specialty.Yoga
        });

        // Assert
        Assert.False(succeeded);
        Assert.NotNull(error);
    }

    [Fact]
    public async Task Delete_BlockedBySession_ErrorMentionsSessions()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var category = new Category { Name = "Yoga" };
        var trainer = NewTrainer("m@test.com", "01100000000", "Trainer M");
        context.Categories.Add(category);
        context.Trainers.Add(trainer);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var trainerId = trainer.Id;
        var categoryId = category.Id;

        context.Sessions.Add(new Session
        {
            Description = "Morning Yoga",
            Capacity = 20,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddHours(1),
            CategoryId = categoryId,
            TrainerId = trainerId
        });
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var service = new TrainerService(new TrainerRepository(context));

        // Act
        var (succeeded, error) = await service.DeleteAsync(trainerId);

        // Assert
        Assert.False(succeeded);
        Assert.Contains("sessions", error, StringComparison.OrdinalIgnoreCase);

        context.ChangeTracker.Clear();
        var notDeleted = context.Trainers.IgnoreQueryFilters().First(t => t.Id == trainerId);
        Assert.False(notDeleted.IsDeleted);
    }

    [Fact]
    public async Task Delete_NoSession_SoftDeletesTrainerAndHidesFromListing()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var trainer = NewTrainer("m@test.com", "01100000000", "Trainer M");
        context.Trainers.Add(trainer);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var trainerId = trainer.Id;

        var service = new TrainerService(new TrainerRepository(context));

        // Act
        var (succeeded, _) = await service.DeleteAsync(trainerId);

        // Assert
        Assert.True(succeeded);

        context.ChangeTracker.Clear();
        var deletedTrainer = context.Trainers.IgnoreQueryFilters().First(t => t.Id == trainerId);
        Assert.True(deletedTrainer.IsDeleted);
        Assert.NotNull(deletedTrainer.DeletedAt);

        var all = await service.GetAllAsync();
        Assert.Empty(all);
    }

    [Fact]
    public async Task Details_MapsAddressFieldsAndSpecialty()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var trainer = NewTrainer("d@test.com", "01100000000", "Trainer D", Specialty.CrossFit);
        trainer.Address.BuildingNumber = 7;
        trainer.Address.Street = "Nile St";
        trainer.Address.City = "Alex";
        context.Trainers.Add(trainer);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var trainerId = trainer.Id;

        var service = new TrainerService(new TrainerRepository(context));

        // Act
        var details = await service.GetDetailsAsync(trainerId);

        // Assert
        Assert.NotNull(details);
        Assert.Equal(trainerId, details.Id);
        Assert.Equal("Trainer D", details.Name);
        Assert.Equal("d@test.com", details.Email);
        Assert.Equal("01100000000", details.Phone);
        Assert.Equal(7, details.BuildingNumber);
        Assert.Equal("Nile St", details.Street);
        Assert.Equal("Alex", details.City);
        Assert.Equal(Specialty.CrossFit, details.Specialty);
        Assert.NotEqual(default(DateTime), details.CreatedAt);
    }

    [Fact]
    public async Task GetAll_HidesSoftDeletedTrainers()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var active = NewTrainer("a@test.com", "01000000001", "Active Trainer");
        var toDelete = NewTrainer("d@test.com", "01100000000", "Deleted Trainer");
        context.Trainers.AddRange(active, toDelete);
        await context.SaveChangesAsync();
        var toDeleteId = toDelete.Id;
        context.ChangeTracker.Clear();

        var trainerToDelete = await context.Trainers.IgnoreQueryFilters().FirstAsync(t => t.Id == toDeleteId);
        context.Trainers.Remove(trainerToDelete);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var service = new TrainerService(new TrainerRepository(context));

        // Act
        var all = await service.GetAllAsync();

        // Assert
        Assert.Single(all);
        Assert.Equal("Active Trainer", all.Single().Name);
    }
}

using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
using PowerGym.DataAccess.Entities.Enums;
using PowerGym.DataAccess.Repositories;
using PowerGym.Tests.TestSupport;

namespace PowerGym.Tests.Repositories;

public class TrainerRepositoryTests
{
    [Fact]
    public async Task Delete_ThrowsWhenSessionsExist()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new TrainerRepository(context);
        var category = new Category { Name = "Strength" };
        var trainer = new Trainer
        {
            Name = "Omar",
            Email = "omar@test.com",
            Phone = "01000000000",
            DateOfBirth = new DateOnly(1985, 3, 3),
            Gender = "Male",
            HireDate = DateTime.Now,
            Address = new Address { BuildingNumber = 1, Street = "Main St", City = "Cairo" },
            Specialty = Specialty.GeneralFitness
        };
        context.Categories.Add(category);
        context.Trainers.Add(trainer);
        await context.SaveChangesAsync();

        context.Sessions.Add(new Session
        {
            Description = "Morning",
            Capacity = 10,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            Category = category,
            Trainer = trainer
        });
        await context.SaveChangesAsync();

        var trainerId = trainer.Id;
        context.ChangeTracker.Clear();

        var trainerToDelete = await repo.GetById(trainerId);
        Assert.NotNull(trainerToDelete);

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => repo.Delete(trainerToDelete));
        Assert.Equal("Cannot delete a trainer that still has sessions.", ex.Message);
    }

    [Fact]
    public async Task Delete_SoftDeletesAndHidesFromGetAll()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new TrainerRepository(context);
        var trainer = new Trainer
        {
            Name = "Sara",
            Email = "sara@test.com",
            Phone = "01100000000",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Gender = "Female",
            HireDate = DateTime.Now,
            Address = new Address { BuildingNumber = 2, Street = "2nd St", City = "Giza" },
            Specialty = Specialty.Yoga
        };
        context.Trainers.Add(trainer);
        await context.SaveChangesAsync();

        var trainerId = trainer.Id;
        context.ChangeTracker.Clear();

        // Act
        var trainerToDelete = await repo.GetById(trainerId);
        Assert.NotNull(trainerToDelete);
        repo.Delete(trainerToDelete);
        var saved = await repo.SaveChanges();

        // Assert soft delete applied (centralized in DbContext)
        Assert.True(saved > 0);
        Assert.True(trainerToDelete.IsDeleted);
        Assert.NotNull(trainerToDelete.DeletedAt);

        // Assert hidden through normal queries (global filter applies)
        context.ChangeTracker.Clear();
        var all = await repo.GetAll();
        Assert.Empty(all);
        var byId = await repo.GetById(trainerId);
        Assert.Null(byId);

        // Assert still visible via IgnoreQueryFilters
        var deleted = await context.Trainers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == trainerId);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDeleted);
        Assert.NotNull(deleted.DeletedAt);
    }

    [Fact]
    public async Task Delete_DoesNotRemoveOwnedAddress()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new TrainerRepository(context);
        var trainer = new Trainer
        {
            Name = "Mona",
            Email = "mona@test.com",
            Phone = "01133333333",
            DateOfBirth = new DateOnly(1991, 7, 7),
            Gender = "Female",
            HireDate = DateTime.Now,
            Address = new Address { BuildingNumber = 8, Street = "8th St", City = "Suez" },
            Specialty = Specialty.Boxing
        };
        context.Trainers.Add(trainer);
        await context.SaveChangesAsync();

        var trainerId = trainer.Id;
        context.ChangeTracker.Clear();

        var trainerToDelete = await repo.GetById(trainerId);
        Assert.NotNull(trainerToDelete);

        // Act
        repo.Delete(trainerToDelete);
        await repo.SaveChanges();
        context.ChangeTracker.Clear();

        // Assert the address values survived the soft delete
        var deleted = await context.Trainers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == trainerId);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDeleted);
        Assert.Equal(8, deleted.Address.BuildingNumber);
        Assert.Equal("8th St", deleted.Address.Street);
        Assert.Equal("Suez", deleted.Address.City);
    }

    [Fact]
    public async Task GetById_InheritedFromGenericRepository()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new TrainerRepository(context);
        var trainer = new Trainer
        {
            Name = "Sara",
            Email = "sara.inherited@test.com",
            Phone = "01100000001",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Gender = "Female",
            HireDate = DateTime.Now,
            Address = new Address { BuildingNumber = 2, Street = "2nd St", City = "Giza" },
            Specialty = Specialty.Yoga
        };
        context.Trainers.Add(trainer);
        await context.SaveChangesAsync();

        var trainerId = trainer.Id;
        context.ChangeTracker.Clear();

        // Act
        var result = await repo.GetById(trainerId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(trainerId, result.Id);
        Assert.Equal("Sara", result.Name);
    }
}

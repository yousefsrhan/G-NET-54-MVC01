using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
using PowerGym.DataAccess.Repositories;
using PowerGym.Tests.TestSupport;

namespace PowerGym.Tests.Repositories;

public class GenericRepositoryTests
{
    [Fact]
    public async Task Add_SaveChanges_GetAll_GetById_Persist()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new GenericRepository<Category>(context);
        var category = new Category { Name = "Strength" };

        // Act
        repo.Add(category);
        var saved = await repo.SaveChanges();

        // Assert
        Assert.Equal(1, saved);
        var all = await repo.GetAll();
        Assert.Single(all);
        var byId = await repo.GetById(category.Id);
        Assert.Equal(category.Id, byId?.Id);
        Assert.Equal("Strength", byId?.Name);
    }

    [Fact]
    public async Task Update_PersistsChangedFields()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new GenericRepository<Category>(context);
        var category = new Category { Name = "Strength" };
        repo.Add(category);
        await repo.SaveChanges();

        // Act
        category.Name = "Cardio";
        repo.Update(category);
        var saved = await repo.SaveChanges();

        // Assert
        Assert.Equal(1, saved);
        var byId = await repo.GetById(category.Id);
        Assert.Equal("Cardio", byId?.Name);
    }

    [Fact]
    public async Task Delete_SoftDeletesRowAndHidesIt()
    {
        // Arrange
        var context = InMemoryDbFactory.Create();
        var repo = new GenericRepository<Category>(context);
        var category = new Category { Name = "Strength" };
        repo.Add(category);
        await repo.SaveChanges();

        // Act
        repo.Delete(category);
        var saved = await repo.SaveChanges();

        // Assert soft delete applied (centralized in DbContext)
        Assert.Equal(1, saved);
        Assert.True(category.IsDeleted);
        Assert.NotNull(category.DeletedAt);

        // Assert hidden through normal query (global filter applies)
        var all = await repo.GetAll();
        Assert.Empty(all);
        var byId = await repo.GetById(category.Id);
        Assert.Null(byId);

        // Assert still visible via IgnoreQueryFilters
        var deleted = await context.Set<Category>()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.Id == category.Id);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDeleted);
        Assert.NotNull(deleted.DeletedAt);
    }
}

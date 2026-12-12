using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace PowerGym.DataAccess.Repositories;

public class CategoryRepository(PowerGymDbContext db) : ICategoryRepository
{

    public async Task<IEnumerable<Category>> GetAll()
       => await db.Categories.ToListAsync();
    public async Task<Category?> GetCategoryById    (int id)
        => await db.Categories.FirstOrDefaultAsync(c => c.Id == id);
    public void Add(Category category)
        => db.Categories.Add(category);
    public void Update(Category category)
        => db.Categories.Update(category);

    public void Delete(Category category)
    {
        if (db.Sessions.Any(s => s.CategoryId == category.Id))
        {
            throw new InvalidOperationException(
                "Cannot delete a category that still has sessions.");
        }

        db.Categories.Remove(category);
    }

    public async Task<int> SaveChanges()
    => await db.SaveChangesAsync();


}

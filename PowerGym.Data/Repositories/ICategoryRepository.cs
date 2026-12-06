using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
namespace PowerGym.DataAccess.Repositories;

public interface ICategoryRepository
{
    // for CRUD operations on Category entity
    // notice whether it returns list (IEnumerable )or single entity ( first or default)
    Task<IEnumerable<Category>> GetAll();
    Task<Category?> GetCategoryById(int id);
    void Add(Category category);
    void Update(Category category);
    void Delete(Category category);

    //returns the number of effected rows
    Task<int> SaveChanges();


}

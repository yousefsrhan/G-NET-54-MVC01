using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
namespace PowerGym.DataAccess.Repositories;

public interface IPlanRepository
{
    // for CRUD operations on Plan entity
    // notice whether it returns list (IEnumerable )or single entity ( first or default)
    Task<IEnumerable<Plan>> GetAll();
    Task<Plan?> GetById(int id);
    void Add(Plan plan);
    void Update(Plan plan);
    void Delete(Plan plan);

    //returns the number of effected rows
    Task<int> SaveChanges();


}

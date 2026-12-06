using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
namespace PowerGym.DataAccess.Repositories;

public interface ITrainerRepository
{
    Task<IEnumerable<Trainer>> GetAll();
    Task<Trainer?> GetTrainerById(int id);
    void Add(Trainer trainer);
    void Update(Trainer trainer);
    void Delete(Trainer trainer);

    Task<int> SaveChanges();
}
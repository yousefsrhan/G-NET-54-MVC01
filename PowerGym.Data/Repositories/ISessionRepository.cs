using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
namespace PowerGym.DataAccess.Repositories;

public interface ISessionRepository
{
    Task<IEnumerable<Session>> GetAll();
    Task<Session?> GetSessionById(int id);
    void Add(Session session);
    void Update(Session session);
    void Delete(Session session);

    Task<int> SaveChanges();
}
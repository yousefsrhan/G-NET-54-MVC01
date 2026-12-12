using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
namespace PowerGym.DataAccess.Repositories;

public interface IMembershipRepository
{
    Task<IEnumerable<Membership>> GetAll();
    Task<Membership?> GetMembershipById(int id);
    void Add(Membership membership);
    void Update(Membership membership);
    void Delete(Membership membership);

    Task<int> SaveChanges();
}
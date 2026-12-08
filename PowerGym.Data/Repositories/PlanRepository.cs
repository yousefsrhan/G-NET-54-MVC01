using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace PowerGym.DataAccess.Repositories;

public class PlanRepository (PowerGymDbContext db) : IPlanRepository 
{

     public async Task<IEnumerable<Plan>> GetAll() 
        => await db.Plans.ToListAsync();
    public async Task<Plan?> GetById(int id) 
        => await db.Plans.FirstOrDefaultAsync(p => p.Id == id);
    public void Add(Plan plan) 
        => db.Plans.Add(plan);
    public void Update(Plan plan)
        => db.Plans.Update(plan);

    public void Delete(Plan plan)
    {
        if (db.Memberships.Any(m => m.PlanId == plan.Id))
        {
            throw new InvalidOperationException(
                "Cannot delete a plan that still has memberships.");
        }

        db.Plans.Remove(plan);
    }

    public async Task<int> SaveChanges()
    => await db.SaveChangesAsync();
    

}

using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
namespace PowerGym.DataAccess.Repositories;

public interface IHealthRecordRepository
{
    Task<IEnumerable<HealthRecord>> GetAll();
    Task<HealthRecord?> GetHealthRecordById(int id);
    void Add(HealthRecord healthRecord);
    void Update(HealthRecord healthRecord);
    void Delete(HealthRecord healthRecord);

    Task<int> SaveChanges();
}
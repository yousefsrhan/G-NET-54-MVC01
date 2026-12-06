using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
namespace PowerGym.DataAccess.Repositories;

public interface IMemberRepository
{
    Task<IEnumerable<Member>> GetAll();
    Task<Member?> GetMemberById(int id);
    void Add(Member member);
    void Update(Member member);
    void Delete(Member member);

    Task<int> SaveChanges();
}
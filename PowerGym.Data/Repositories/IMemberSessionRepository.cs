using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
namespace PowerGym.DataAccess.Repositories;

public interface IMemberSessionRepository
{
    Task<IEnumerable<MemberSession>> GetAll();
    Task<MemberSession?> GetMemberSessionById(int memberId, int sessionId);
    void Add(MemberSession memberSession);
    void Update(MemberSession memberSession);
    void Delete(MemberSession memberSession);

    Task<int> SaveChanges();
}
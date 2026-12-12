using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Repositories;

public class GenericRepository<T>(PowerGymDbContext db) : IGenericRepository<T> where T : BaseEntity
{
    protected readonly PowerGymDbContext _db = db;
    protected readonly DbSet<T> _dbSet = db.Set<T>();

    public virtual async Task<IEnumerable<T>> GetAll() => await _dbSet.ToListAsync();

    public virtual async Task<T?> GetById(int id) => await _dbSet.FirstOrDefaultAsync(e => e.Id == id);

    public virtual void Add(T entity) => _dbSet.Add(entity);

    public virtual void Update(T entity) => _dbSet.Update(entity);

    public virtual void Delete(T entity) => _dbSet.Remove(entity);

    public virtual Task<int> SaveChanges() => _db.SaveChangesAsync();
}

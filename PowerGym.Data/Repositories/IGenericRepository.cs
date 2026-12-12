using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Repositories;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task<IEnumerable<T>> GetAll();
    Task<T?> GetById(int id);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task<int> SaveChanges();
}

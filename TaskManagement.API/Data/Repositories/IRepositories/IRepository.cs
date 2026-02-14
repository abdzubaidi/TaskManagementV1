using System.Linq.Expressions;
using TaskManagement.API.Data;

namespace TaskManagement.API.Data.Repositories.IRepositories
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(object id);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> filter, string? includeProperties = null);
        Task CreateAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}

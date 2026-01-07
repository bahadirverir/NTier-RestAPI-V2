using System.Linq.Expressions;

namespace Repositories.Abstract
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync(bool trackChanges, CancellationToken cancellationToken = default);
        Task<T> GetByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default);
        Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default);
        void Update(T entity);
        void Delete(int id);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
    }
}

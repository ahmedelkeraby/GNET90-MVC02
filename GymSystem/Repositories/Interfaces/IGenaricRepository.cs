using GymSystem.Entites;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        public Task<int> CountAsync(Expression<Func<T, bool>>? predicate, CancellationToken ct = default);
        public Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
        Task<int> AddAsync(T entity, CancellationToken ct = default);
        Task<int> UpdateAsync(T entity,CancellationToken ct = default);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool Tracking = false, CancellationToken ct = default);
        Task<int> DeleteAsync(T entity, CancellationToken ct = default);
    }
}

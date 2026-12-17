using AutoMapper.Execution;
using GymSystem.Entites;
using GymSystem.Repositories.Interfaces;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace GymSystem.Repositories.Classes
    
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly GymContext _dbcontext;

        public GenericRepository(GymContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<int> AddAsync(T entity, CancellationToken ct = default)
        {
            _dbcontext.Set<T>().Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbcontext.Set<T>().AnyAsync(predicate, ct);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate, CancellationToken ct = default)
        {
            return predicate is null ? await _dbcontext.Set<T>().CountAsync(ct)
                   : await _dbcontext.Set<T>().CountAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(T entity, CancellationToken ct = default)
        {
            _dbcontext.Set<T>().Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool Tracking = false, CancellationToken ct = default)
        {
            return await (Tracking ? _dbcontext.Set<T>().FirstOrDefaultAsync(predicate, ct) : _dbcontext.Set<T>().AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Set<T>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<int> UpdateAsync(T entity, CancellationToken ct = default)
        {
            _dbcontext.Set<T>().Update(entity);
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                 return await _dbcontext.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                
                return 0;
            }
           
        }
    }
}

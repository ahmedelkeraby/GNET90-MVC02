using GymSystem.Entites;
using GymSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

using System.Linq.Expressions;

namespace GymSystem.Repositories.Classes
{
    public class PlanRespository : GenericRepository<Plan>, IPlanRepository
    {
        private readonly GymContext _dbContext;

        public PlanRespository(GymContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? predicate, CancellationToken ct = default)
        {
            if (predicate is not null)
                return await _dbContext.Plans.AsNoTracking().Where(predicate).ToListAsync(ct);
            return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Set<Plan>().FindAsync([id], ct);
        }

        public async Task<int> UpdatedAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
                return 0;
            
            }
        }

        
    }
}

using GymSystem.Entites;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan ,bool>>? predicate, CancellationToken ct = default);
        
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdatedAsync(CancellationToken ct = default);

    }
}

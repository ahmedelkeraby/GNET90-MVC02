using GymSystem.Entites;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Interfaces
{
    public interface IMemberRepository  
    {
       public Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
       public Task<Member?> GetMemberWithMemberShipAsync(int id,CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
        Task<int> AddAsync(Member member, CancellationToken ct = default);

    }
}

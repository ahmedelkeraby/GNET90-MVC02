using GymSystem.Entites;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Interfaces
{
    public interface IMemberShipRepository : IGenericRepository<MemberShip>
    {
        Task<IEnumerable<MemberShip>> GetAllMembershipWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>> predicate = null, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDate(int memberId, DateTime dateTime, CancellationToken ct);

    }
}

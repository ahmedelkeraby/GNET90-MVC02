using GymSystem.Entites;
using GymSystem.Repositories.Interfaces;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Repositories.Classes
{
    public class MemberShipRepository : GenericRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GymContext _dbContext;

        public MemberShipRepository(GymContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext; 
           
        }

        public async Task<IEnumerable<MemberShip>> GetAllMembershipWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>> predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.Memberships.AsNoTracking().Include(m => m.Plan).
                Include(m => m.Member);

            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDate(int memberId, DateTime dateTime, CancellationToken ct)
        {
          return await  _dbContext.Memberships.AsNoTracking().Where(M => M.MemberId == memberId && M.EndDate > dateTime)
                                                .Select(m => m.EndDate)
                                                .MaxAsync(enddate => (DateTime?)enddate, ct);
        }
    }
}
